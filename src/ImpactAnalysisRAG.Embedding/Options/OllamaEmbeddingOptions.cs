namespace ImpactAnalysisRAG.Embedding.Options;

public sealed class OllamaEmbeddingOptions
{
    public const string SectionName = "Ollama:Embedding";

    public string BaseUrl { get; set; } = "http://localhost:11434";

    public string Model { get; set; } = "nomic-embed-text";
}
