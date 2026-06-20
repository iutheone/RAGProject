namespace ImpactAnalysisRAG.Domain.Enums;

/// <summary>
/// Identifies the origin of a document in the knowledge base.
/// Each value maps to a connector and indexing strategy.
/// </summary>
public enum SourceType
{
    Ticket = 0,
    Confluence = 1,
    BackendCode = 2,
    FrontendCode = 3,
    DatabaseSchema = 4
}
