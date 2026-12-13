using System.Globalization;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RAGnaRock.Application.Common.Interfaces;
using RAGnaRock.Application.Embeddings;
using RAGnaRock.Application.Products;
using RAGnaRock.Domain.Entities;

namespace RAGnaRock.Application.Search;

public class SearchHitDto
{
    public ProductDto Product { get; set; } = new();
    public double Score { get; set; }
}

public class SemanticSearchResult
{
    public string Query { get; set; } = string.Empty;
    public List<SearchHitDto> Hits { get; set; } = new();
    public string Explanation { get; set; } = string.Empty;
    public bool ExplainedByLanguageModel { get; set; }
    public string EmbeddingSource { get; set; } = string.Empty;
}

public record SemanticSearchQuery(string Query, int Top = 5) : IRequest<SemanticSearchResult>;

// RAG akışı: 1) sorguyu vektöre çevir, 2) en yakın ürünleri bul (retrieval),
// 3) bulunan ürünleri dil modeline verip açıklama üret (generation).
public class SemanticSearchQueryHandler : IRequestHandler<SemanticSearchQuery, SemanticSearchResult>
{
    // Gemini vektörlerinde ilgisiz ürünler bile ~0.6 benzerlik alır; bu yüzden %65'in altındakileri göstermiyoruz.
    private const double GeminiMinimumScore = 0.65;

    // Yerel kelime vektöründe skorlar daha dağınık: en iyi skorun yarısına kadar olanlar gösterilir.
    private const double LocalRelativeThreshold = 0.5;

    private readonly IApplicationDbContext _context;
    private readonly IEmbeddingService _embeddings;
    private readonly IAnswerGenerator _answers;
    private readonly IMapper _mapper;

    public SemanticSearchQueryHandler(
        IApplicationDbContext context,
        IEmbeddingService embeddings,
        IAnswerGenerator answers,
        IMapper mapper)
    {
        _context = context;
        _embeddings = embeddings;
        _answers = answers;
        _mapper = mapper;
    }

    public async Task<SemanticSearchResult> Handle(SemanticSearchQuery request, CancellationToken cancellationToken)
    {
        var query = request.Query?.Trim() ?? string.Empty;
        var result = new SemanticSearchResult { Query = query };
        if (query.Length == 0)
        {
            return result;
        }

        var products = await _context.Products
            .Include(product => product.Category)
            .Include(product => product.Embeddings)
            .ToListAsync(cancellationToken);

        if (products.Count == 0)
        {
            result.Explanation = "Katalogda henüz ürün yok.";
            return result;
        }

        // 1) Sorgunun vektörü ve kayıtlı ürün vektörleriyle karşılaştırma
        var queryVector = await _embeddings.EmbedQueryAsync(query, cancellationToken);
        await RefreshStaleEmbeddingsAsync(products, queryVector, cancellationToken);

        var scored = products
            .Select(product => (Product: product, Vector: VectorMath.Parse(product.Embeddings.Select(item => item.Vector).FirstOrDefault())))
            .Where(item => queryVector.Length > 0 && item.Vector.Length == queryVector.Length)
            .Select(item => (item.Product, Score: VectorMath.CosineSimilarity(queryVector, item.Vector)))
            .ToList();

        var usedLocalFallback = scored.Count == 0;
        if (usedLocalFallback)
        {
            // Gemini'ye ulaşılamadı ya da ürünler farklı bir modelle vektörleştirilmiş: yerel yönteme düş.
            var localQuery = VectorMath.LocalEmbed(query);
            scored = products
                .Select(product => (Product: product, Score: VectorMath.CosineSimilarity(localQuery, VectorMath.LocalEmbed(LocalText(product)))))
                .ToList();
            result.EmbeddingSource = $"Yerel kelime vektörü ({DescriptionEmbedder.Size} boyut)";
        }
        else
        {
            usedLocalFallback = queryVector.Length == DescriptionEmbedder.Size;
            result.EmbeddingSource = queryVector.Length == DescriptionEmbedder.Size
                ? $"Yerel kelime vektörü ({DescriptionEmbedder.Size} boyut)"
                : $"Gemini embedding ({queryVector.Length} boyut)";
        }

        // 2) Retrieval: benzerliği eşiğin üstündeki en yakın ürünler (en az 1 sonuç her zaman gösterilir).
        var ordered = scored
            .Where(item => item.Score > 0)
            .OrderByDescending(item => item.Score)
            .ToList();
        var bestScore = ordered.Count > 0 ? ordered[0].Score : 0;
        var minimumScore = usedLocalFallback
            ? bestScore * LocalRelativeThreshold
            : Math.Min(GeminiMinimumScore, bestScore);

        result.Hits = ordered
            .Where(item => item.Score >= minimumScore)
            .Take(request.Top)
            .Select(item =>
            {
                var dto = _mapper.Map<ProductDto>(item.Product);
                dto.EmbeddingVector = string.Empty; // cevabı hafif tutmak için vektörü göndermiyoruz
                return new SearchHitDto { Product = dto, Score = Math.Round(item.Score, 4) };
            })
            .ToList();

        // 3) Generation: dil modeli bulunan ürünlere dayanarak açıklar
        var explanation = result.Hits.Count > 0
            ? await _answers.ExplainAsync(query, result.Hits, cancellationToken)
            : null;

        result.ExplainedByLanguageModel = explanation != null;
        result.Explanation = explanation ?? TemplateExplanation(result.Hits);

        return result;
    }

    // Kendini onarma: Gemini şu an çalışıyor ama bazı ürünlerin vektörü eski/yerel kalmışsa
    // (örneğin uygulama açılırken Gemini yoğundu) o ürünlerin vektörlerini şimdi yeniliyoruz.
    private async Task RefreshStaleEmbeddingsAsync(List<Product> products, float[] queryVector, CancellationToken cancellationToken)
    {
        var geminiWorks = queryVector.Length == _embeddings.Dimensions && queryVector.Length != DescriptionEmbedder.Size;
        if (!geminiWorks)
        {
            return;
        }

        var stale = products
            .Where(product => VectorMath.Parse(product.Embeddings.Select(item => item.Vector).FirstOrDefault()).Length != queryVector.Length)
            .ToList();
        if (stale.Count == 0)
        {
            return;
        }

        foreach (var product in stale)
        {
            await ProductEmbeddingUpdater.RefreshAsync(_context, _embeddings, product, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private static string LocalText(Product product)
    {
        return $"{product.Name}. {ProductEmbeddingUpdater.DocumentText(product.Category?.Name ?? string.Empty, product.Description)}";
    }

    private static string TemplateExplanation(List<SearchHitDto> hits)
    {
        if (hits.Count == 0)
        {
            return "Bu isteğe uyan bir ürün bulunamadı. Farklı kelimelerle tekrar deneyebilirsin.";
        }

        var best = hits[0];
        var text = $"İsteğine anlamca en yakın ürün {best.Product.Name} (benzerlik %{(best.Score * 100).ToString("0", CultureInfo.InvariantCulture)}).";
        if (hits.Count > 1)
        {
            text += " Diğer adaylar: " + string.Join(", ", hits.Skip(1).Select(hit => hit.Product.Name)) + ".";
        }

        return text;
    }
}
