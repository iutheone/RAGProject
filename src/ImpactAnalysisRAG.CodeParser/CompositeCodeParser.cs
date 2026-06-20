using System.Text.RegularExpressions;
using ImpactAnalysisRAG.Application.Common.Interfaces;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ImpactAnalysisRAG.CodeParser;

public sealed class CompositeCodeParser : ICodeParser
{
    private readonly RoslynCSharpParser _csharpParser = new();
    private readonly TypeScriptCodeParser _typescriptParser = new();

    public IReadOnlyList<ParsedCodeUnit> Parse(string fileName, string content, CodeLanguage language)
        => language switch
        {
            CodeLanguage.CSharp => _csharpParser.Parse(fileName, content),
            CodeLanguage.TypeScript => _typescriptParser.Parse(fileName, content),
            _ => throw new ArgumentOutOfRangeException(nameof(language), language, "Unsupported language.")
        };
}

internal sealed class RoslynCSharpParser
{
    public IReadOnlyList<ParsedCodeUnit> Parse(string fileName, string content)
    {
        var tree = CSharpSyntaxTree.ParseText(content, path: fileName);
        var root = tree.GetRoot();
        var units = new List<ParsedCodeUnit>();

        foreach (var classDecl in root.DescendantNodes().OfType<ClassDeclarationSyntax>())
        {
            units.Add(new ParsedCodeUnit
            {
                Name = classDecl.Identifier.Text,
                Kind = "class",
                Content = classDecl.ToFullString()
            });
        }

        foreach (var interfaceDecl in root.DescendantNodes().OfType<InterfaceDeclarationSyntax>())
        {
            units.Add(new ParsedCodeUnit
            {
                Name = interfaceDecl.Identifier.Text,
                Kind = "interface",
                Content = interfaceDecl.ToFullString()
            });
        }

        if (units.Count == 0)
        {
            units.Add(new ParsedCodeUnit
            {
                Name = Path.GetFileNameWithoutExtension(fileName),
                Kind = "file",
                Content = content
            });
        }

        return units;
    }
}

/// <summary>
/// Tree-sitter-style structural parsing for TS/TSX using regex heuristics.
/// Replace with native Tree-sitter binding when available.
/// </summary>
internal sealed class TypeScriptCodeParser
{
    private static readonly Regex ComponentRegex = new(
        @"(export\s+(?:default\s+)?(?:function|const)\s+([A-Z][A-Za-z0-9_]*))",
        RegexOptions.Compiled | RegexOptions.Multiline);

    private static readonly Regex FunctionRegex = new(
        @"(export\s+(?:async\s+)?function\s+([a-zA-Z_][A-Za-z0-9_]*)|export\s+const\s+([a-zA-Z_][A-Za-z0-9_]*)\s*=\s*(?:async\s*)?\()",
        RegexOptions.Compiled | RegexOptions.Multiline);

    public IReadOnlyList<ParsedCodeUnit> Parse(string fileName, string content)
    {
        var units = new List<ParsedCodeUnit>();
        var lines = content.Split('\n');

        foreach (Match match in ComponentRegex.Matches(content))
        {
            var name = match.Groups[1].Value;
            units.Add(new ParsedCodeUnit
            {
                Name = name,
                Kind = "component",
                Content = ExtractBlock(content, match.Index, lines)
            });
        }

        foreach (Match match in FunctionRegex.Matches(content))
        {
            var name = match.Groups[1].Success ? match.Groups[1].Value : match.Groups[2].Value;
            if (units.Any(u => u.Name == name))
            {
                continue;
            }

            units.Add(new ParsedCodeUnit
            {
                Name = name,
                Kind = "function",
                Content = ExtractBlock(content, match.Index, lines)
            });
        }

        if (units.Count == 0)
        {
            units.Add(new ParsedCodeUnit
            {
                Name = Path.GetFileNameWithoutExtension(fileName),
                Kind = "file",
                Content = content
            });
        }

        return units;
    }

    private static string ExtractBlock(string content, int startIndex, string[] lines)
    {
        var startLine = content[..startIndex].Count(c => c == '\n');
        var endLine = Math.Min(startLine + 80, lines.Length - 1);
        return string.Join('\n', lines.Skip(startLine).Take(endLine - startLine + 1));
    }
}
