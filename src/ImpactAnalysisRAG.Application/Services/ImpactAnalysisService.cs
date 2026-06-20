using ImpactAnalysisRAG.Application.Common.Interfaces;
using ImpactAnalysisRAG.Application.Models;
using ImpactAnalysisRAG.Application.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ImpactAnalysisRAG.Application.Services;

/// <summary>
/// Core use case: retrieve relevant chunks, build a grounded prompt, and call the LLM.
/// </summary>
public sealed class ImpactAnalysisService : IImpactAnalysisService
{
    private readonly IRetrievalService _retrievalService;
    private readonly IChatCompletionService _chatCompletionService;
    private readonly RetrievalOptions _options;
    private readonly ILogger<ImpactAnalysisService> _logger;

    public ImpactAnalysisService(
        IRetrievalService retrievalService,
        IChatCompletionService chatCompletionService,
        IOptions<RetrievalOptions> options,
        ILogger<ImpactAnalysisService> logger)
    {
        _retrievalService = retrievalService;
        _chatCompletionService = chatCompletionService;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<ChatResponse> AnalyzeAsync(ChatRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Question);

        _logger.LogInformation("Starting impact analysis for question: {Question}", request.Question);

        var chunks = await _retrievalService.RetrieveAsync(
            request.Question,
            _options.TopK,
            cancellationToken);

        var contextChunks = chunks.Take(_options.MaxContextChunks).ToList();
        var prompt = ImpactAnalysisPromptBuilder.Build(request.Question, contextChunks);

        _logger.LogDebug("Built prompt with {ChunkCount} context chunks", contextChunks.Count);

        var answer = await _chatCompletionService.CompleteAsync(prompt, cancellationToken);

        return new ChatResponse { Answer = answer };
    }
}
