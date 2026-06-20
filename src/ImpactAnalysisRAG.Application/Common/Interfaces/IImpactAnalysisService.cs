using ImpactAnalysisRAG.Application.Models;

namespace ImpactAnalysisRAG.Application.Common.Interfaces;

/// <summary>
/// Orchestrates retrieval-augmented impact analysis for a user question.
/// </summary>
public interface IImpactAnalysisService
{
    Task<ChatResponse> AnalyzeAsync(ChatRequest request, CancellationToken cancellationToken = default);
}
