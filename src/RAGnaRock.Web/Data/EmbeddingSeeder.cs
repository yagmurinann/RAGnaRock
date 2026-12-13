using Microsoft.EntityFrameworkCore;
using RAGnaRock.Application.Embeddings;
using RAGnaRock.Domain.Entities;
using RAGnaRock.Infrastructure;

namespace RAGnaRock.Web.Data;

public static class EmbeddingSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var products = await context.Products.Include(product => product.Embeddings).ToListAsync();

        foreach (var product in products)
        {
            var vector = DescriptionEmbedder.Create(product.Description);
            var embedding = product.Embeddings.FirstOrDefault();
            if (embedding == null)
            {
                product.Embeddings.Add(new ProductEmbedding { Vector = vector });
            }
            else if (embedding.Vector != vector)
            {
                embedding.Vector = vector;
            }
        }

        await context.SaveChangesAsync();
    }
}
