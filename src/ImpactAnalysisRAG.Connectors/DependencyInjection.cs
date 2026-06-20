using ImpactAnalysisRAG.Application.Common.Interfaces;
using ImpactAnalysisRAG.Connectors.Options;
using Microsoft.Extensions.DependencyInjection;

namespace ImpactAnalysisRAG.Connectors;

public static class DependencyInjection
{
    public static IServiceCollection AddFileConnectors(this IServiceCollection services)
    {
        services.AddOptions<ConnectorOptions>()
            .BindConfiguration(ConnectorOptions.SectionName);

        services.AddSingleton<IDataSourceConnector, FileTicketConnector>();
        services.AddSingleton<IDataSourceConnector, FileConfluenceConnector>();
        services.AddSingleton<IDataSourceConnector, FileBackendCodeConnector>();
        services.AddSingleton<IDataSourceConnector, FileFrontendCodeConnector>();
        services.AddSingleton<IDataSourceConnector, SqlSchemaConnector>();

        return services;
    }
}
