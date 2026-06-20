using ImpactAnalysisRAG.Application.Common.Interfaces;
using ImpactAnalysisRAG.Embedding.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ImpactAnalysisRAG.Embedding;

public static class DependencyInjection
{
    public static IServiceCollection AddOllamaEmbedding(this IServiceCollection services)
    {
        services.AddOptions<OllamaEmbeddingOptions>()
            .BindConfiguration(OllamaEmbeddingOptions.SectionName);

        services.AddHttpClient<IEmbeddingService, OllamaEmbeddingService>((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<OllamaEmbeddingOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromMinutes(5);
        });

        return services;
    }
}
