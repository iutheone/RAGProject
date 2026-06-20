namespace ImpactAnalysisRAG.Application.Models;

/// <summary>
/// Output contract returned after impact analysis completes.
/// </summary>
public sealed class ChatResponse
{
    public required string Answer { get; init; }
}
