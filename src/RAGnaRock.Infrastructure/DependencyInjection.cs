using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RAGnaRock.Application.Common.Interfaces;
using RAGnaRock.Infrastructure.Ai;

namespace RAGnaRock.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

        // Gemini ayarları. API anahtarı appsettings.json'a değil, User Secrets'a yazılır.
        var gemini = new GeminiSettings
        {
            ApiKey = configuration["Gemini:ApiKey"] ?? string.Empty,
            EmbeddingModel = configuration["Gemini:EmbeddingModel"] ?? "gemini-embedding-2",
            ChatModel = configuration["Gemini:ChatModel"] ?? "gemini-3.8-flash",
            FallbackChatModel = configuration["Gemini:FallbackChatModel"] ?? "gemini-3.5-flash-lite",
            EmbeddingDimensions = int.TryParse(configuration["Gemini:EmbeddingDimensions"], out var dimensions) ? dimensions : 768
        };

        services.AddSingleton(provider => new GeminiClient(
            new HttpClient { Timeout = Timeout.InfiniteTimeSpan }, // süre sınırı her istekte ayrı veriliyor
            gemini,
            provider.GetRequiredService<ILogger<GeminiClient>>()));

        services.AddScoped<IEmbeddingService, GeminiEmbeddingService>();
        services.AddScoped<IAnswerGenerator, GeminiAnswerGenerator>();

        return services;
    }
}
