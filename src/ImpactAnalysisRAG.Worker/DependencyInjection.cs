using Microsoft.Extensions.DependencyInjection;

namespace ImpactAnalysisRAG.Worker;

public static class DependencyInjection
{
    public static IServiceCollection AddWorker(this IServiceCollection services)
    {
        services.AddHostedService<IndexingBackgroundService>();
        return services;
    }
}
