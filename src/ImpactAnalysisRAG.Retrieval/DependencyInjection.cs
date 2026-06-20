using ImpactAnalysisRAG.Application.Common.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace ImpactAnalysisRAG.Retrieval;

public static class DependencyInjection
{
    public static IServiceCollection AddRetrieval(this IServiceCollection services)
    {
        services.AddScoped<IRetrievalService, RetrievalService>();
        return services;
    }
}
