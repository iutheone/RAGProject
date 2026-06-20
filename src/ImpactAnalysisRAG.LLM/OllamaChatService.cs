using System.Net.Http.Json;
using System.Text.Json.Serialization;
using ImpactAnalysisRAG.Application.Common.Interfaces;
using ImpactAnalysisRAG.LLM.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ImpactAnalysisRAG.LLM;

public sealed class OllamaChatService : IChatCompletionService
{
    private readonly HttpClient _httpClient;
    private readonly OllamaChatOptions _options;
    private readonly ILogger<OllamaChatService> _logger;

    public OllamaChatService(
        HttpClient httpClient,
        IOptions<OllamaChatOptions> options,
        ILogger<OllamaChatService> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<string> CompleteAsync(string prompt, CancellationToken cancellationToken = default)
    {
        var request = new OllamaChatRequest
        {
            Model = _options.Model,
            Messages =
            [
                new OllamaChatMessage { Role = "system", Content = "You are a precise software impact analysis assistant." },
                new OllamaChatMessage { Role = "user", Content = prompt }
            ],
            Stream = false,
            Options = new OllamaChatModelOptions { Temperature = _options.Temperature }
        };

        _logger.LogDebug("Sending chat completion request to Ollama model {Model}", _options.Model);

        var response = await _httpClient.PostAsJsonAsync("/api/chat", request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<OllamaChatResponse>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("Empty chat response from Ollama.");

        return payload.Message?.Content ?? string.Empty;
    }

    private sealed class OllamaChatRequest
    {
        [JsonPropertyName("model")]
        public string Model { get; init; } = string.Empty;

        [JsonPropertyName("messages")]
        public List<OllamaChatMessage> Messages { get; init; } = [];

        [JsonPropertyName("stream")]
        public bool Stream { get; init; }

        [JsonPropertyName("options")]
        public OllamaChatModelOptions? Options { get; init; }
    }

    private sealed class OllamaChatMessage
    {
        [JsonPropertyName("role")]
        public string Role { get; init; } = string.Empty;

        [JsonPropertyName("content")]
        public string Content { get; init; } = string.Empty;
    }

    private sealed class OllamaChatModelOptions
    {
        [JsonPropertyName("temperature")]
        public double Temperature { get; init; }
    }

    private sealed class OllamaChatResponse
    {
        [JsonPropertyName("message")]
        public OllamaChatMessage? Message { get; init; }
    }
}
