using ImpactAnalysisRAG.Application.Common.Interfaces;
using ImpactAnalysisRAG.Connectors.Options;
using ImpactAnalysisRAG.Domain.Entities;
using ImpactAnalysisRAG.Domain.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ImpactAnalysisRAG.Connectors;

public sealed class FileConfluenceConnector : IDataSourceConnector
{
    private readonly ConnectorOptions _options;
    private readonly ILogger<FileConfluenceConnector> _logger;

    public FileConfluenceConnector(IOptions<ConnectorOptions> options, ILogger<FileConfluenceConnector> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public string Name => "FileConfluenceConnector";

    public async Task<IReadOnlyList<Document>> FetchDocumentsAsync(CancellationToken cancellationToken = default)
    {
        var documents = new List<Document>();
        var directory = ResolvePath(_options.ConfluencePath);

        if (!Directory.Exists(directory))
        {
            _logger.LogWarning("Confluence directory not found: {Path}", directory);
            return documents;
        }

        foreach (var file in Directory.EnumerateFiles(directory, "*.md"))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var content = await File.ReadAllTextAsync(file, cancellationToken);
            var documentName = Path.GetFileNameWithoutExtension(file);
            var title = content.Split('\n').FirstOrDefault(l => l.StartsWith("# "))?.TrimStart('#', ' ') ?? documentName;

            documents.Add(new Document
            {
                Id = $"confluence-{documentName}",
                SourceType = SourceType.Confluence,
                Title = title,
                Content = content,
                Metadata = new Dictionary<string, string>
                {
                    ["sourceType"] = SourceType.Confluence.ToString(),
                    ["fileName"] = Path.GetFileName(file),
                    ["documentName"] = documentName
                }
            });
        }

        _logger.LogInformation("Loaded {Count} confluence documents from {Path}", documents.Count, directory);
        return documents;
    }

    private static string ResolvePath(string path) => Path.IsPathRooted(path) ? path : Path.GetFullPath(path);
}
