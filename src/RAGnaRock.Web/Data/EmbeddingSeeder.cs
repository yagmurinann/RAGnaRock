using Microsoft.EntityFrameworkCore;
using RAGnaRock.Application.Common.Interfaces;
using RAGnaRock.Application.Embeddings;
using RAGnaRock.Infrastructure;

namespace RAGnaRock.Web.Data;

public static class EmbeddingSeeder
{
    // Vektörü olmayan ya da başka bir modelle üretilmiş (boyutu farklı) ürünlerin vektörlerini yeniler.
    // Örneğin Gemini anahtarı eklenince 32 boyutlu yerel vektörler 768 boyutlu Gemini vektörleriyle değişir.
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var embeddings = scope.ServiceProvider.GetRequiredService<IEmbeddingService>();

        var products = await context.Products
            .Include(product => product.Category)
            .Include(product => product.Embeddings)
            .ToListAsync();

        foreach (var product in products)
        {
            var current = VectorMath.Parse(product.Embeddings.FirstOrDefault()?.Vector);
            if (current.Length == embeddings.Dimensions)
            {
                continue;
            }

            await ProductEmbeddingUpdater.RefreshAsync(context, embeddings, product, CancellationToken.None);
        }

        await context.SaveChangesAsync();
    }
}
