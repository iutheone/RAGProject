namespace ImpactAnalysisRAG.Application.Common.Interfaces;

/// <summary>
/// Parses source code into logical units for chunking (Roslyn for C#, Tree-sitter-style for TS).
/// </summary>
public interface ICodeParser
{
    IReadOnlyList<ParsedCodeUnit> Parse(string fileName, string content, CodeLanguage language);
}

public enum CodeLanguage
{
    CSharp,
    TypeScript
}

public sealed class ParsedCodeUnit
{
    public required string Name { get; init; }

    public required string Kind { get; init; }

    public required string Content { get; init; }
}
