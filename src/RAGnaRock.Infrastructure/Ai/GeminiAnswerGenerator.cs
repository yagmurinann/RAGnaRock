using System.Globalization;
using System.Text;
using RAGnaRock.Application.Common.Interfaces;
using RAGnaRock.Application.Search;

namespace RAGnaRock.Infrastructure.Ai;

// RAG'in "generation" adımı: bulunan ürünleri bağlam olarak verip Gemini'den açıklama ister.
public sealed class GeminiAnswerGenerator : IAnswerGenerator
{
    private const string SystemInstruction =
        "Sen RAGnaRock e-ticaret sitesinin alışveriş asistanısın. " +
        "Yalnızca sana verilen ürün listesine dayanarak cevap ver; listede olmayan bir ürün, özellik ya da fiyat uydurma. " +
        "Müşterinin isteğine en uygun ürünü ve nedenini açıkla, uygun başka bir seçenek varsa onu da kısaca an. " +
        "Listede isteğe gerçekten uyan bir ürün yoksa bunu açıkça söyle. " +
        "Türkçe, samimi ve en fazla 4 cümle yaz. Markdown, madde işareti veya başlık kullanma.";

    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

    private readonly GeminiClient _gemini;

    public GeminiAnswerGenerator(GeminiClient gemini)
    {
        _gemini = gemini;
    }

    public async Task<string?> ExplainAsync(string query, IReadOnlyList<SearchHitDto> hits, CancellationToken cancellationToken)
    {
        var prompt = new StringBuilder();
        prompt.AppendLine($"Müşterinin isteği: \"{query}\"");
        prompt.AppendLine();
        prompt.AppendLine("Anlamca en yakın bulunan ürünler (benzerliğe göre sıralı):");

        for (var i = 0; i < hits.Count; i++)
        {
            var product = hits[i].Product;
            var stock = product.Stock > 0 ? $"stokta {product.Stock} adet" : "stokta yok";
            prompt.AppendLine($"{i + 1}. {product.Name} | {product.CategoryName} | {product.Price.ToString("N2", Turkish)} TL | {stock}");
            prompt.AppendLine($"   Açıklama: {product.Description}");
        }

        var answer = await _gemini.GenerateAsync(SystemInstruction, prompt.ToString(), cancellationToken);
        return answer?.Replace("**", string.Empty);
    }
}
