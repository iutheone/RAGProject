using ImpactAnalysisRAG.Application.Common.Interfaces;
using ImpactAnalysisRAG.Application.Models;
using MediatR;

namespace ImpactAnalysisRAG.Application.Features.Chat;

/// <summary>
/// MediatR handler that delegates to <see cref="IImpactAnalysisService"/>.
/// Keeps API endpoints thin and testable.
/// </summary>
public sealed class ChatQueryHandler : IRequestHandler<ChatQuery, ChatResponse>
{
    private readonly IImpactAnalysisService _impactAnalysisService;

    public ChatQueryHandler(IImpactAnalysisService impactAnalysisService)
    {
        _impactAnalysisService = impactAnalysisService;
    }

    public Task<ChatResponse> Handle(ChatQuery request, CancellationToken cancellationToken)
    {
        var chatRequest = new ChatRequest { Question = request.Question };
        return _impactAnalysisService.AnalyzeAsync(chatRequest, cancellationToken);
    }
}
