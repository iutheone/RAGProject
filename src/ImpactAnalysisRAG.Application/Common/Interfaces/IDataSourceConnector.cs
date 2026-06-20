using ImpactAnalysisRAG.Domain.Entities;

namespace ImpactAnalysisRAG.Application.Common.Interfaces;

/// <summary>
/// Abstraction for loading documents from a specific source (files today; Azure DevOps, Confluence, Git later).
/// </summary>
public interface IDataSourceConnector
{
    string Name { get; }

    Task<IReadOnlyList<Document>> FetchDocumentsAsync(CancellationToken cancellationToken = default);
}
