using System.Text;
using ImpactAnalysisRAG.Domain.Entities;

namespace ImpactAnalysisRAG.Application.Services;

/// <summary>
/// Builds grounded prompts from retrieved context chunks.
/// Separated from the orchestrator to support future prompt templates and GraphRAG.
/// </summary>
public static class ImpactAnalysisPromptBuilder
{
    public static string Build(string question, IReadOnlyList<RetrievedChunk> chunks)
    {
        var builder = new StringBuilder();

        builder.AppendLine("You are an expert software impact analysis assistant.");
        builder.AppendLine("Answer the user's question using ONLY the provided context.");
        builder.AppendLine("If the context is insufficient, say what is missing.");
        builder.AppendLine("Cite source types and file/ticket names when relevant.");
        builder.AppendLine();
        builder.AppendLine("### Context");

        for (var i = 0; i < chunks.Count; i++)
        {
            var chunk = chunks[i];
            builder.AppendLine($"[{i + 1}] Source: {chunk.SourceType}");

            foreach (var (key, value) in chunk.Metadata)
            {
                builder.AppendLine($"    {key}: {value}");
            }

            builder.AppendLine(chunk.Content);
            builder.AppendLine();
        }

        builder.AppendLine("### Question");
        builder.AppendLine(question);

        return builder.ToString();
    }
}
