using ImpactAnalysisRAG.Domain.Enums;

namespace ImpactAnalysisRAG.Domain.Entities;

/// <summary>
/// A segment of a document produced by the chunking service, ready for embedding and indexing.
/// </summary>
public sealed class DocumentChunk
{
    public required string Id { get; init; }

    public required string DocumentId { get; init; }

    public required SourceType SourceType { get; init; }

    public required string Content { get; init; }

    public IReadOnlyDictionary<string, string> Metadata { get; init; }
        = new Dictionary<string, string>();
}
