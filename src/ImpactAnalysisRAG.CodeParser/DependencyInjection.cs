using ImpactAnalysisRAG.Application.Common.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace ImpactAnalysisRAG.CodeParser;

public static class DependencyInjection
{
    public static IServiceCollection AddCodeParsing(this IServiceCollection services)
    {
        services.AddSingleton<ICodeParser, CompositeCodeParser>();
        return services;
    }
}
