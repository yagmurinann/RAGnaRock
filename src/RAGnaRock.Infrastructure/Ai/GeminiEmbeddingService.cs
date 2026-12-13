using RAGnaRock.Application.Common.Interfaces;
using RAGnaRock.Application.Embeddings;

namespace RAGnaRock.Infrastructure.Ai;

// Gemini embedding modeliyle vektör üretir; anahtar yoksa veya hata olursa yerel yönteme düşer.
public sealed class GeminiEmbeddingService : IEmbeddingService
{
    private readonly GeminiClient _gemini;

    public GeminiEmbeddingService(GeminiClient gemini)
    {
        _gemini = gemini;
    }

    public int Dimensions => _gemini.Settings.IsConfigured
        ? _gemini.Settings.EmbeddingDimensions
        : DescriptionEmbedder.Size;

    public async Task<float[]> EmbedDocumentAsync(string title, string text, CancellationToken cancellationToken)
    {
        // gemini-embedding-2 görev tipini metnin başındaki önekten anlar.
        var vector = await _gemini.EmbedAsync($"title: {title} | text: {text}", cancellationToken);
        return vector ?? VectorMath.LocalEmbed($"{title}. {text}");
    }

    public async Task<float[]> EmbedQueryAsync(string query, CancellationToken cancellationToken)
    {
        var vector = await _gemini.EmbedAsync($"task: search result | query: {query}", cancellationToken);
        return vector ?? VectorMath.LocalEmbed(query);
    }
}
