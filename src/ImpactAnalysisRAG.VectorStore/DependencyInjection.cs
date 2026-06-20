using ImpactAnalysisRAG.Application.Common.Interfaces;
using ImpactAnalysisRAG.VectorStore.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Qdrant.Client;

namespace ImpactAnalysisRAG.VectorStore;

public static class DependencyInjection
{
    public static IServiceCollection AddQdrantVectorStore(this IServiceCollection services)
    {
        services.AddOptions<QdrantOptions>()
            .BindConfiguration(QdrantOptions.SectionName);

        services.AddSingleton(sp =>
        {
            var options = sp.GetRequiredService<IOptions<QdrantOptions>>().Value;
            return new QdrantClient(options.Host, options.Port);
        });

        services.AddSingleton<IVectorStore, QdrantVectorStore>();

        return services;
    }
}
