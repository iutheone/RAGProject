using ImpactAnalysisRAG.Domain.Entities;

namespace ImpactAnalysisRAG.Application.Common.Interfaces;

/// <summary>
/// Retrieves the most relevant chunks for a natural-language question.
/// </summary>
public interface IRetrievalService
{
    Task<IReadOnlyList<RetrievedChunk>> RetrieveAsync(
        string question,
        int topK,
        CancellationToken cancellationToken = default);
}
