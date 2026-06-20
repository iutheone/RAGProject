namespace ImpactAnalysisRAG.Application.Models;

/// <summary>
/// Input contract for the chat / impact analysis use case.
/// </summary>
public sealed class ChatRequest
{
    public required string Question { get; init; }
}
