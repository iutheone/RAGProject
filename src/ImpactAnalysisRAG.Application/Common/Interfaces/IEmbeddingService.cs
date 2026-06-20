namespace ImpactAnalysisRAG.Application.Common.Interfaces;

/// <summary>
/// Generates vector embeddings via Ollama (nomic-embed-text).
/// </summary>
public interface IEmbeddingService
{
    Task<float[]> GenerateEmbeddingAsync(string text, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<float[]>> GenerateEmbeddingsAsync(
        IReadOnlyList<string> texts,
        CancellationToken cancellationToken = default);
}
