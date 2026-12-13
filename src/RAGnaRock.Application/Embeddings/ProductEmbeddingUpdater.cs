using Microsoft.EntityFrameworkCore;
using RAGnaRock.Application.Common.Interfaces;
using RAGnaRock.Domain.Entities;

namespace RAGnaRock.Application.Embeddings;

public static class ProductEmbeddingUpdater
{
    // Ürünün adı, kategorisi ve açıklamasından vektör üretip ProductEmbeddings tablosuna yazar.
    // SaveChangesAsync çağıran tarafa bırakılır.
    public static async Task RefreshAsync(
        IApplicationDbContext context,
        IEmbeddingService embeddings,
        Product product,
        CancellationToken cancellationToken)
    {
        // Kategori güncellemede değişmiş olabilir; adı her zaman CategoryId'ye göre alıyoruz.
        var categoryName = product.Category != null && product.Category.Id == product.CategoryId
            ? product.Category.Name
            : (await context.Categories.FindAsync([product.CategoryId], cancellationToken))?.Name ?? string.Empty;

        var vector = await embeddings.EmbedDocumentAsync(product.Name, DocumentText(categoryName, product.Description), cancellationToken);
        var serialized = VectorMath.Serialize(vector);

        var existing = product.Id == 0
            ? null
            : await context.ProductEmbeddings.FirstOrDefaultAsync(item => item.ProductId == product.Id, cancellationToken);

        if (existing == null)
        {
            product.Embeddings.Add(new ProductEmbedding { Vector = serialized });
        }
        else
        {
            existing.Vector = serialized;
        }
    }

    public static string DocumentText(string categoryName, string description)
    {
        return $"Kategori: {categoryName}. {description}";
    }
}
