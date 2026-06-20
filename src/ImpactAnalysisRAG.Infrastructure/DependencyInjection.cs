using ImpactAnalysisRAG.Application.Common.Interfaces;
using ImpactAnalysisRAG.CodeParser;
using ImpactAnalysisRAG.Connectors;
using ImpactAnalysisRAG.Embedding;
using ImpactAnalysisRAG.Infrastructure.Chunking;
using ImpactAnalysisRAG.Infrastructure.Indexing;
using ImpactAnalysisRAG.LLM;
using ImpactAnalysisRAG.Retrieval;
using ImpactAnalysisRAG.VectorStore;
using Microsoft.Extensions.DependencyInjection;

namespace ImpactAnalysisRAG.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IChunkService, TextChunkService>();
        services.AddScoped<IIndexingService, IndexingService>();

        services.AddCodeParsing();
        services.AddFileConnectors();
        services.AddOllamaEmbedding();
        services.AddOllamaChat();
        services.AddQdrantVectorStore();
        services.AddRetrieval();

        return services;
    }
}
