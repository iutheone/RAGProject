using ImpactAnalysisRAG.Domain.Enums;

namespace ImpactAnalysisRAG.Domain.Entities;

/// <summary>
/// Canonical representation of a raw document loaded from any data source connector.
/// Connectors produce documents; the chunking pipeline consumes them.
/// </summary>
public sealed class Document
{
    public required string Id { get; init; }

    public required SourceType SourceType { get; init; }

    public required string Title { get; init; }

    public required string Content { get; init; }

    /// <summary>
    /// Connector-specific metadata preserved through chunking and retrieval
    /// (e.g. ticketId, className, componentName, tableName).
    /// </summary>
    public IReadOnlyDictionary<string, string> Metadata { get; init; }
        = new Dictionary<string, string>();
}
