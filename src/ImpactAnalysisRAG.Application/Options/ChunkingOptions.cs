namespace ImpactAnalysisRAG.Application.Options;

/// <summary>
/// Configuration for text chunking behavior.
/// </summary>
public sealed class ChunkingOptions
{
    public const string SectionName = "Chunking";

    public int MaxChunkSize { get; set; } = 1000;

    public int ChunkOverlap { get; set; } = 200;
}
