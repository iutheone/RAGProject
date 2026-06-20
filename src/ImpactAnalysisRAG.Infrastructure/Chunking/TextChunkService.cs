using ImpactAnalysisRAG.Application.Common.Interfaces;
using ImpactAnalysisRAG.Application.Options;
using ImpactAnalysisRAG.Domain.Entities;
using Microsoft.Extensions.Options;

namespace ImpactAnalysisRAG.Infrastructure.Chunking;

public sealed class TextChunkService : IChunkService
{
    private readonly ChunkingOptions _options;

    public TextChunkService(IOptions<ChunkingOptions> options)
    {
        _options = options.Value;
    }

    public IReadOnlyList<DocumentChunk> ChunkDocument(Document document)
    {
        if (document.Content.Length <= _options.MaxChunkSize)
        {
            return
            [
                CreateChunk(document, document.Content, 0)
            ];
        }

        var chunks = new List<DocumentChunk>();
        var start = 0;
        var index = 0;

        while (start < document.Content.Length)
        {
            var length = Math.Min(_options.MaxChunkSize, document.Content.Length - start);
            var slice = document.Content.Substring(start, length);
            chunks.Add(CreateChunk(document, slice, index));
            index++;

            if (start + length >= document.Content.Length)
            {
                break;
            }

            start += _options.MaxChunkSize - _options.ChunkOverlap;
        }

        return chunks;
    }

    private static DocumentChunk CreateChunk(Document document, string content, int index)
    {
        var metadata = new Dictionary<string, string>(document.Metadata)
        {
            ["chunkIndex"] = index.ToString()
        };

        return new DocumentChunk
        {
            Id = Guid.NewGuid().ToString(),
            DocumentId = document.Id,
            SourceType = document.SourceType,
            Content = content,
            Metadata = metadata
        };
    }
}
