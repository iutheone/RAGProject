namespace ImpactAnalysisRAG.Application.Options;

/// <summary>
/// Configuration for the retrieval and prompt-building pipeline.
/// </summary>
public sealed class RetrievalOptions
{
    public const string SectionName = "Retrieval";

    public int TopK { get; set; } = 5;

    public int MaxContextChunks { get; set; } = 5;
}
