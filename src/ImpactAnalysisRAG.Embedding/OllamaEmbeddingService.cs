using System.Net.Http.Json;
using System.Text.Json.Serialization;
using ImpactAnalysisRAG.Application.Common.Interfaces;
using ImpactAnalysisRAG.Embedding.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ImpactAnalysisRAG.Embedding;

public sealed class OllamaEmbeddingService : IEmbeddingService
{
    private readonly HttpClient _httpClient;
    private readonly OllamaEmbeddingOptions _options;
    private readonly ILogger<OllamaEmbeddingService> _logger;

    public OllamaEmbeddingService(
        HttpClient httpClient,
        IOptions<OllamaEmbeddingOptions> options,
        ILogger<OllamaEmbeddingService> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<float[]> GenerateEmbeddingAsync(string text, CancellationToken cancellationToken = default)
    {
        var results = await GenerateEmbeddingsAsync([text], cancellationToken);
        return results[0];
    }

    public async Task<IReadOnlyList<float[]>> GenerateEmbeddingsAsync(
        IReadOnlyList<string> texts,
        CancellationToken cancellationToken = default)
    {
        var results = new List<float[]>(texts.Count);

        foreach (var text in texts)
        {
            var request = new OllamaEmbedRequest { Model = _options.Model, Input = text };
            var response = await _httpClient.PostAsJsonAsync("/api/embed", request, cancellationToken);
            response.EnsureSuccessStatusCode();

            var payload = await response.Content.ReadFromJsonAsync<OllamaEmbedResponse>(cancellationToken: cancellationToken)
                ?? throw new InvalidOperationException("Empty embedding response from Ollama.");

            if (payload.Embeddings is { Count: > 0 } nested && nested[0] is { Count: > 0 })
            {
                results.Add(nested[0].ToArray());
            }
            else if (payload.Embedding is { Count: > 0 })
            {
                results.Add(payload.Embedding.ToArray());
            }
            else
            {
                throw new InvalidOperationException("Ollama returned no embedding vector.");
            }

            _logger.LogDebug("Generated embedding for text length {Length}", text.Length);
        }

        return results;
    }

    private sealed class OllamaEmbedRequest
    {
        [JsonPropertyName("model")]
        public string Model { get; init; } = string.Empty;

        [JsonPropertyName("input")]
        public string Input { get; init; } = string.Empty;
    }

    private sealed class OllamaEmbedResponse
    {
        [JsonPropertyName("embedding")]
        public List<float>? Embedding { get; init; }

        [JsonPropertyName("embeddings")]
        public List<List<float>>? Embeddings { get; init; }
    }
}
