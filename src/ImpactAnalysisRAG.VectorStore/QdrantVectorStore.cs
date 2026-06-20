using ImpactAnalysisRAG.Application.Common.Interfaces;
using ImpactAnalysisRAG.Domain.Entities;
using ImpactAnalysisRAG.Domain.Enums;
using ImpactAnalysisRAG.VectorStore.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace ImpactAnalysisRAG.VectorStore;

public sealed class QdrantVectorStore : IVectorStore
{
    private readonly QdrantClient _client;
    private readonly QdrantOptions _options;
    private readonly ILogger<QdrantVectorStore> _logger;
    private bool _collectionEnsured;

    public QdrantVectorStore(
        QdrantClient client,
        IOptions<QdrantOptions> options,
        ILogger<QdrantVectorStore> logger)
    {
        _client = client;
        _options = options.Value;
        _logger = logger;
    }

    public async Task UpsertAsync(
        IReadOnlyList<DocumentChunk> chunks,
        IReadOnlyList<float[]> embeddings,
        CancellationToken cancellationToken = default)
    {
        if (chunks.Count != embeddings.Count)
        {
            throw new ArgumentException("Chunks and embeddings count must match.");
        }

        await EnsureCollectionAsync(cancellationToken);

        var points = new List<PointStruct>(chunks.Count);

        for (var i = 0; i < chunks.Count; i++)
        {
            var chunk = chunks[i];
            var payload = chunk.Metadata.ToDictionary(kvp => kvp.Key, kvp => (Value)kvp.Value);
            payload["sourceType"] = chunk.SourceType.ToString();
            payload["documentId"] = chunk.DocumentId;
            payload["content"] = chunk.Content;

            points.Add(new PointStruct
            {
                Id = new PointId { Uuid = chunk.Id },
                Vectors = embeddings[i],
                Payload = { payload }
            });
        }

        await _client.UpsertAsync(_options.CollectionName, points, cancellationToken: cancellationToken);
        _logger.LogInformation("Upserted {Count} vectors into Qdrant collection {Collection}", points.Count, _options.CollectionName);
    }

    public async Task<IReadOnlyList<RetrievedChunk>> SearchAsync(
        float[] queryEmbedding,
        int topK,
        CancellationToken cancellationToken = default)
    {
        await EnsureCollectionAsync(cancellationToken);

        var results = await _client.SearchAsync(
            _options.CollectionName,
            queryEmbedding,
            limit: (ulong)topK,
            cancellationToken: cancellationToken);

        return results.Select(point =>
        {
            var metadata = point.Payload
                .Where(kvp => kvp.Key is not ("content" or "sourceType" or "documentId"))
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value.StringValue);

            var sourceType = Enum.TryParse<SourceType>(GetPayloadString(point.Payload, "sourceType"), out var parsed)
                ? parsed
                : SourceType.Confluence;

            return new RetrievedChunk
            {
                Id = point.Id.Uuid,
                SourceType = sourceType,
                Content = GetPayloadString(point.Payload, "content"),
                Score = point.Score,
                Metadata = metadata
            };
        }).ToList();
    }

    private async Task EnsureCollectionAsync(CancellationToken cancellationToken)
    {
        if (_collectionEnsured)
        {
            return;
        }

        var exists = await _client.CollectionExistsAsync(_options.CollectionName, cancellationToken);
        if (!exists)
        {
            await _client.CreateCollectionAsync(
                _options.CollectionName,
                new VectorParams { Size = (ulong)_options.VectorSize, Distance = Distance.Cosine },
                cancellationToken: cancellationToken);

            _logger.LogInformation("Created Qdrant collection {Collection}", _options.CollectionName);
        }

        _collectionEnsured = true;
    }

    private static string GetPayloadString(Google.Protobuf.Collections.MapField<string, Value> payload, string key)
        => payload.TryGetValue(key, out var value) ? value.StringValue : string.Empty;
}
