using ImpactAnalysisRAG.Application.Common.Interfaces;
using ImpactAnalysisRAG.Application.Options;
using ImpactAnalysisRAG.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ImpactAnalysisRAG.Application;

/// <summary>
/// Registers Application-layer services, MediatR handlers, and options.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(configuration =>
            configuration.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

        services.AddOptions<RetrievalOptions>()
            .BindConfiguration(RetrievalOptions.SectionName);

        services.AddOptions<IndexingOptions>()
            .BindConfiguration(IndexingOptions.SectionName);

        services.AddOptions<ChunkingOptions>()
            .BindConfiguration(ChunkingOptions.SectionName);

        services.AddScoped<IImpactAnalysisService, ImpactAnalysisService>();

        return services;
    }
}
