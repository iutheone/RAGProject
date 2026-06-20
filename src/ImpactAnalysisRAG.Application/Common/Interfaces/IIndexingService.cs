namespace ImpactAnalysisRAG.Application.Common.Interfaces;

/// <summary>
/// Indexes all documents from registered connectors into the vector store.
/// </summary>
public interface IIndexingService
{
    Task IndexAllAsync(CancellationToken cancellationToken = default);
}
