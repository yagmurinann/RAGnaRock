using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace RAGnaRock.Infrastructure.Ai;

// Gemini REST API'si için küçük istemci: embedContent ve generateContent.
public sealed class GeminiClient
{
    private const string BaseUrl = "https://generativelanguage.googleapis.com/v1beta/models/";

    // Embedding hızlıdır: kısa süre bekleyip birkaç kez deneriz.
    private static readonly TimeSpan EmbeddingTimeout = TimeSpan.FromSeconds(10);
    private const int EmbeddingAttempts = 3;

    // Metin üretimi daha uzun sürer: daha uzun bekleriz ama aynı modeli tekrar denemeyiz, yedek modele geçeriz.
    private static readonly TimeSpan GenerationTimeout = TimeSpan.FromSeconds(25);
    private const int GenerationAttempts = 1;

    private readonly HttpClient _http;
    private readonly ILogger<GeminiClient> _logger;
    private readonly ConcurrentDictionary<string, DateTime> _pausedUntil = new();

    public GeminiClient(HttpClient http, GeminiSettings settings, ILogger<GeminiClient> logger)
    {
        _http = http;
        Settings = settings;
        _logger = logger;
    }

    public GeminiSettings Settings { get; }

    public async Task<float[]?> EmbedAsync(string text, CancellationToken cancellationToken)
    {
        var body = new
        {
            content = new { parts = new[] { new { text } } },
            outputDimensionality = Settings.EmbeddingDimensions
        };

        // Embedding modeli için yedek model kullanmıyoruz: farklı modelin vektörleri karşılaştırılamaz.
        using var document = await PostAsync(Settings.EmbeddingModel, "embedContent", body,
            EmbeddingTimeout, EmbeddingAttempts, cancellationToken);
        if (document == null
            || !document.RootElement.TryGetProperty("embedding", out var embedding)
            || !embedding.TryGetProperty("values", out var values))
        {
            return null;
        }

        return values.EnumerateArray().Select(value => value.GetSingle()).ToArray();
    }

    public async Task<string?> GenerateAsync(string systemInstruction, string prompt, CancellationToken cancellationToken)
    {
        var body = new
        {
            systemInstruction = new { parts = new[] { new { text = systemInstruction } } },
            contents = new[] { new { role = "user", parts = new[] { new { text = prompt } } } },
            // Gemini 3 varsayılan olarak uzun "düşünür"; kısa bir açıklama için düşük seviye yeterli ve çok daha hızlı.
            generationConfig = new { thinkingConfig = new { thinkingLevel = "low" } }
        };

        // Asıl model yoğunsa daha hafif yedek modeli deniyoruz.
        foreach (var model in new[] { Settings.ChatModel, Settings.FallbackChatModel }.Distinct())
        {
            using var document = await PostAsync(model, "generateContent", body,
                GenerationTimeout, GenerationAttempts, cancellationToken);
            var answer = ReadText(document);
            if (answer != null)
            {
                return answer;
            }
        }

        return null;
    }

    private static string? ReadText(JsonDocument? document)
    {
        if (document == null
            || !document.RootElement.TryGetProperty("candidates", out var candidates)
            || candidates.GetArrayLength() == 0
            || !candidates[0].TryGetProperty("content", out var content)
            || !content.TryGetProperty("parts", out var parts))
        {
            return null;
        }

        var builder = new StringBuilder();
        foreach (var part in parts.EnumerateArray())
        {
            // Modelin "düşünme" parçalarını atlıyoruz, sadece cevabı alıyoruz.
            if (part.TryGetProperty("thought", out var thought) && thought.ValueKind == JsonValueKind.True)
            {
                continue;
            }

            if (part.TryGetProperty("text", out var text))
            {
                builder.Append(text.GetString());
            }
        }

        var answer = builder.ToString().Trim();
        return answer.Length == 0 ? null : answer;
    }

    private async Task<JsonDocument?> PostAsync(
        string model,
        string method,
        object body,
        TimeSpan timeout,
        int maxAttempts,
        CancellationToken cancellationToken)
    {
        // Anahtar yoksa ya da bu model az önce art arda hata verdiyse denemiyoruz; çağıran taraf yedeğe düşer.
        if (!Settings.IsConfigured
            || (_pausedUntil.TryGetValue(model, out var pausedUntil) && DateTime.UtcNow < pausedUntil))
        {
            return null;
        }

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            // Her istek için ayrı süre sınırı.
            using var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutSource.CancelAfter(timeout);

            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, $"{BaseUrl}{model}:{method}")
                {
                    Content = JsonContent.Create(body)
                };
                request.Headers.Add("x-goog-api-key", Settings.ApiKey);

                using var response = await _http.SendAsync(request, timeoutSource.Token);
                if (response.IsSuccessStatusCode)
                {
                    await using var stream = await response.Content.ReadAsStreamAsync(timeoutSource.Token);
                    return await JsonDocument.ParseAsync(stream, cancellationToken: timeoutSource.Token);
                }

                var error = await response.Content.ReadAsStringAsync(timeoutSource.Token);
                _logger.LogWarning("Gemini isteği başarısız oldu ({Model}, deneme {Attempt}/{Max}, {Status}): {Error}",
                    model, attempt, maxAttempts, (int)response.StatusCode, error);

                // 503 (yoğunluk), 429 (kota) gibi geçici hatalarda tekrar deniyoruz, diğerlerinde vazgeçiyoruz.
                if (!IsTransient(response.StatusCode))
                {
                    return null;
                }
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                _logger.LogWarning("Gemini {Seconds} saniyede cevap vermedi ({Model}, deneme {Attempt}/{Max}).",
                    timeout.TotalSeconds, model, attempt, maxAttempts);
            }
            catch (Exception exception) when (exception is HttpRequestException or JsonException)
            {
                _logger.LogWarning("Gemini'ye ulaşılamadı ({Model}, deneme {Attempt}/{Max}): {Message}",
                    model, attempt, maxAttempts, exception.Message);
            }

            if (attempt < maxAttempts)
            {
                await Task.Delay(TimeSpan.FromSeconds(attempt), cancellationToken);
            }
        }

        // Hiçbir deneme olmadıysa bu modeli kısa bir süre denemiyoruz ki sayfa her istekte beklemesin.
        _pausedUntil[model] = DateTime.UtcNow.AddSeconds(20);
        return null;
    }

    private static bool IsTransient(HttpStatusCode status)
    {
        return status is HttpStatusCode.TooManyRequests
            or HttpStatusCode.InternalServerError
            or HttpStatusCode.ServiceUnavailable
            or HttpStatusCode.GatewayTimeout;
    }
}
