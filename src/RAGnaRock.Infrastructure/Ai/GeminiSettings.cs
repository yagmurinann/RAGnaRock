namespace RAGnaRock.Infrastructure.Ai;

public sealed class GeminiSettings
{
    public string ApiKey { get; init; } = string.Empty;
    public string EmbeddingModel { get; init; } = "gemini-embedding-2";
    public string ChatModel { get; init; } = "gemini-3.8-flash";
    public string FallbackChatModel { get; init; } = "gemini-3.5-flash-lite";
    public int EmbeddingDimensions { get; init; } = 768;

    public bool IsConfigured => !string.IsNullOrWhiteSpace(ApiKey);
}
