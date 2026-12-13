namespace RAGnaRock.Application.Common.Interfaces;

// Metni anlam vektörüne (embedding) çevirir. Gerçek uygulaması Infrastructure katmanında (Gemini).
public interface IEmbeddingService
{
    // Bu servisin ürettiği vektörlerin boyutu (Gemini: 768, yerel yedek: 32).
    int Dimensions { get; }

    Task<float[]> EmbedDocumentAsync(string title, string text, CancellationToken cancellationToken);

    Task<float[]> EmbedQueryAsync(string query, CancellationToken cancellationToken);
}
