using ImpactAnalysisRAG.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace ImpactAnalysisRAG.Infrastructure.Indexing;

public sealed class IndexingService : IIndexingService
{
    private readonly IEnumerable<IDataSourceConnector> _connectors;
    private readonly IChunkService _chunkService;
    private readonly IEmbeddingService _embeddingService;
    private readonly IVectorStore _vectorStore;
    private readonly ILogger<IndexingService> _logger;

    public IndexingService(
        IEnumerable<IDataSourceConnector> connectors,
        IChunkService chunkService,
        IEmbeddingService embeddingService,
        IVectorStore vectorStore,
        ILogger<IndexingService> logger)
    {
        _connectors = connectors;
        _chunkService = chunkService;
        _embeddingService = embeddingService;
        _vectorStore = vectorStore;
        _logger = logger;
    }

    public async Task IndexAllAsync(CancellationToken cancellationToken = default)
    {
        var allChunks = new List<Domain.Entities.DocumentChunk>();

        foreach (var connector in _connectors)
        {
            _logger.LogInformation("Fetching documents from connector {Connector}", connector.Name);
            var documents = await connector.FetchDocumentsAsync(cancellationToken);

            foreach (var document in documents)
            {
                var chunks = _chunkService.ChunkDocument(document);
                allChunks.AddRange(chunks);
            }
        }

        if (allChunks.Count == 0)
        {
            _logger.LogWarning("No documents found to index.");
            return;
        }

        _logger.LogInformation("Generating embeddings for {Count} chunks", allChunks.Count);

        const int batchSize = 16;
        for (var i = 0; i < allChunks.Count; i += batchSize)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var batch = allChunks.Skip(i).Take(batchSize).ToList();
            var texts = batch.Select(c => c.Content).ToList();
            var embeddings = await _embeddingService.GenerateEmbeddingsAsync(texts, cancellationToken);
            await _vectorStore.UpsertAsync(batch, embeddings, cancellationToken);
        }

        _logger.LogInformation("Indexing completed. Total chunks indexed: {Count}", allChunks.Count);
    }
}
