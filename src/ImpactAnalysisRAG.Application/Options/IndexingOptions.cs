namespace ImpactAnalysisRAG.Application.Options;

/// <summary>
/// Configuration for the indexing background worker.
/// </summary>
public sealed class IndexingOptions
{
    public const string SectionName = "Indexing";

    public bool RunOnStartup { get; set; } = true;

    public string DataRootPath { get; set; } = "data";
}
