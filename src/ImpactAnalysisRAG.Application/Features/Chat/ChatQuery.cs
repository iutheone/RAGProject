using ImpactAnalysisRAG.Application.Models;
using MediatR;

namespace ImpactAnalysisRAG.Application.Features.Chat;

/// <summary>
/// CQRS query representing a user impact-analysis question.
/// </summary>
public sealed record ChatQuery(string Question) : IRequest<ChatResponse>;
