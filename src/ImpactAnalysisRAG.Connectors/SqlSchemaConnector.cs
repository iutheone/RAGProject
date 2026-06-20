using System.Text.RegularExpressions;
using ImpactAnalysisRAG.Application.Common.Interfaces;
using ImpactAnalysisRAG.Connectors.Options;
using ImpactAnalysisRAG.Domain.Entities;
using ImpactAnalysisRAG.Domain.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ImpactAnalysisRAG.Connectors;

public sealed class SqlSchemaConnector : IDataSourceConnector
{
    private static readonly Regex TableRegex = new(
        @"CREATE\s+TABLE\s+(?:\[?(\w+)\]?\.)?\[?(\w+)\]?",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private readonly ConnectorOptions _options;
    private readonly ILogger<SqlSchemaConnector> _logger;

    public SqlSchemaConnector(IOptions<ConnectorOptions> options, ILogger<SqlSchemaConnector> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public string Name => "SqlSchemaConnector";

    public async Task<IReadOnlyList<Document>> FetchDocumentsAsync(CancellationToken cancellationToken = default)
    {
        var documents = new List<Document>();
        var directory = ResolvePath(_options.DatabasePath);

        if (!Directory.Exists(directory))
        {
            _logger.LogWarning("Database directory not found: {Path}", directory);
            return documents;
        }

        foreach (var file in Directory.EnumerateFiles(directory, "*.sql"))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var content = await File.ReadAllTextAsync(file, cancellationToken);
            var fileName = Path.GetFileName(file);

            foreach (Match match in TableRegex.Matches(content))
            {
                var schema = match.Groups[1].Success ? match.Groups[1].Value : "dbo";
                var tableName = match.Groups[2].Value;
                var tableBlock = ExtractTableBlock(content, match.Index);

                documents.Add(new Document
                {
                    Id = $"sql-{schema}-{tableName}",
                    SourceType = SourceType.DatabaseSchema,
                    Title = $"{schema}.{tableName}",
                    Content = tableBlock,
                    Metadata = new Dictionary<string, string>
                    {
                        ["sourceType"] = SourceType.DatabaseSchema.ToString(),
                        ["fileName"] = fileName,
                        ["tableName"] = tableName,
                        ["schema"] = schema
                    }
                });
            }

            if (!TableRegex.IsMatch(content))
            {
                documents.Add(new Document
                {
                    Id = $"sql-{Path.GetFileNameWithoutExtension(file)}",
                    SourceType = SourceType.DatabaseSchema,
                    Title = Path.GetFileNameWithoutExtension(file),
                    Content = content,
                    Metadata = new Dictionary<string, string>
                    {
                        ["sourceType"] = SourceType.DatabaseSchema.ToString(),
                        ["fileName"] = fileName
                    }
                });
            }
        }

        _logger.LogInformation("Loaded {Count} SQL schema documents from {Path}", documents.Count, directory);
        return documents;
    }

    private static string ExtractTableBlock(string content, int startIndex)
    {
        var endIndex = content.IndexOf(");", startIndex, StringComparison.Ordinal);
        if (endIndex < 0)
        {
            return content[startIndex..Math.Min(startIndex + 1500, content.Length)];
        }

        return content[startIndex..(endIndex + 2)];
    }

    private static string ResolvePath(string path) => Path.IsPathRooted(path) ? path : Path.GetFullPath(path);
}
