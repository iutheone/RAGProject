namespace ImpactAnalysisRAG.LLM.Options;

public sealed class OllamaChatOptions
{
    public const string SectionName = "Ollama:Chat";

    public string BaseUrl { get; set; } = "http://localhost:11434";

    public string Model { get; set; } = "qwen3:8b";

    public double Temperature { get; set; } = 0.2;
}
