using ImpactAnalysisRAG.Application.Common.Interfaces;
using ImpactAnalysisRAG.Connectors.Options;
using ImpactAnalysisRAG.Domain.Entities;
using ImpactAnalysisRAG.Domain.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ImpactAnalysisRAG.Connectors;

public sealed class FileFrontendCodeConnector : IDataSourceConnector
{
    private readonly ConnectorOptions _options;
    private readonly ICodeParser _codeParser;
    private readonly ILogger<FileFrontendCodeConnector> _logger;

    public FileFrontendCodeConnector(
        IOptions<ConnectorOptions> options,
        ICodeParser codeParser,
        ILogger<FileFrontendCodeConnector> logger)
    {
        _options = options.Value;
        _codeParser = codeParser;
        _logger = logger;
    }

    public string Name => "FileFrontendCodeConnector";

    public async Task<IReadOnlyList<Document>> FetchDocumentsAsync(CancellationToken cancellationToken = default)
    {
        var documents = new List<Document>();
        var directory = ResolvePath(_options.FrontendPath);

        if (!Directory.Exists(directory))
        {
            _logger.LogWarning("Frontend directory not found: {Path}", directory);
            return documents;
        }

        foreach (var file in Directory.EnumerateFiles(directory, "*.*")
                     .Where(f => f.EndsWith(".tsx", StringComparison.OrdinalIgnoreCase)
                                 || f.EndsWith(".ts", StringComparison.OrdinalIgnoreCase)))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var content = await File.ReadAllTextAsync(file, cancellationToken);
            var fileName = Path.GetFileName(file);
            var units = _codeParser.Parse(fileName, content, CodeLanguage.TypeScript);

            foreach (var unit in units)
            {
                documents.Add(new Document
                {
                    Id = $"frontend-{fileName}-{unit.Name}",
                    SourceType = SourceType.FrontendCode,
                    Title = unit.Name,
                    Content = unit.Content,
                    Metadata = new Dictionary<string, string>
                    {
                        ["sourceType"] = SourceType.FrontendCode.ToString(),
                        ["fileName"] = fileName,
                        ["componentName"] = unit.Name,
                        ["kind"] = unit.Kind
                    }
                });
            }
        }

        _logger.LogInformation("Loaded {Count} frontend code documents from {Path}", documents.Count, directory);
        return documents;
    }

    private static string ResolvePath(string path) => Path.IsPathRooted(path) ? path : Path.GetFullPath(path);
}
