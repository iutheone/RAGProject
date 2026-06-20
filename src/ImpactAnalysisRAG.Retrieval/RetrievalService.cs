using ImpactAnalysisRAG.Application.Common.Interfaces;
using ImpactAnalysisRAG.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace ImpactAnalysisRAG.Retrieval;

public sealed class RetrievalService : IRetrievalService
{
    private readonly IEmbeddingService _embeddingService;
    private readonly IVectorStore _vectorStore;
    private readonly ILogger<RetrievalService> _logger;

    public RetrievalService(
        IEmbeddingService embeddingService,
        IVectorStore vectorStore,
        ILogger<RetrievalService> logger)
    {
        _embeddingService = embeddingService;
        _vectorStore = vectorStore;
        _logger = logger;
    }

    public async Task<IReadOnlyList<RetrievedChunk>> RetrieveAsync(
        string question,
        int topK,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Retrieving top {TopK} chunks for question", topK);

        var embedding = await _embeddingService.GenerateEmbeddingAsync(question, cancellationToken);
        var chunks = await _vectorStore.SearchAsync(embedding, topK, cancellationToken);

        _logger.LogDebug("Retrieved {Count} chunks", chunks.Count);
        return chunks;
    }
}
