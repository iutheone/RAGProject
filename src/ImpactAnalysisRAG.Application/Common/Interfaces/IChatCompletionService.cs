namespace ImpactAnalysisRAG.Application.Common.Interfaces;

/// <summary>
/// LLM chat completion port (Ollama qwen3:8b implementation in Infrastructure).
/// </summary>
public interface IChatCompletionService
{
    Task<string> CompleteAsync(string prompt, CancellationToken cancellationToken = default);
}
