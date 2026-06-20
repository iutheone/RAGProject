using ImpactAnalysisRAG.Domain.Entities;

namespace ImpactAnalysisRAG.Application.Common.Interfaces;

/// <summary>
/// Vector store port (Qdrant implementation in Infrastructure).
/// </summary>
public interface IVectorStore
{
    Task UpsertAsync(
        IReadOnlyList<DocumentChunk> chunks,
        IReadOnlyList<float[]> embeddings,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RetrievedChunk>> SearchAsync(
        float[] queryEmbedding,
        int topK,
        CancellationToken cancellationToken = default);
}
