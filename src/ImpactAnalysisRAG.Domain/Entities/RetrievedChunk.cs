using ImpactAnalysisRAG.Domain.Enums;

namespace ImpactAnalysisRAG.Domain.Entities;

/// <summary>
/// A chunk returned from vector search, enriched with a relevance score.
/// Used by the impact analysis service to ground LLM responses.
/// </summary>
public sealed class RetrievedChunk
{
    public required string Id { get; init; }

    public required SourceType SourceType { get; init; }

    public required string Content { get; init; }

    public float Score { get; init; }

    public IReadOnlyDictionary<string, string> Metadata { get; init; }
        = new Dictionary<string, string>();
}
