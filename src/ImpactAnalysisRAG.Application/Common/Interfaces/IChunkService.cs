using ImpactAnalysisRAG.Domain.Entities;

namespace ImpactAnalysisRAG.Application.Common.Interfaces;

/// <summary>
/// Splits documents into smaller, metadata-preserving chunks for embedding.
/// </summary>
public interface IChunkService
{
    IReadOnlyList<DocumentChunk> ChunkDocument(Document document);
}
