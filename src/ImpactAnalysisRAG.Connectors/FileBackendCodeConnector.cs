using ImpactAnalysisRAG.Application.Common.Interfaces;
using ImpactAnalysisRAG.Connectors.Options;
using ImpactAnalysisRAG.Domain.Entities;
using ImpactAnalysisRAG.Domain.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ImpactAnalysisRAG.Connectors;

public sealed class FileBackendCodeConnector : IDataSourceConnector
{
    private readonly ConnectorOptions _options;
    private readonly ICodeParser _codeParser;
    private readonly ILogger<FileBackendCodeConnector> _logger;

    public FileBackendCodeConnector(
        IOptions<ConnectorOptions> options,
        ICodeParser codeParser,
        ILogger<FileBackendCodeConnector> logger)
    {
        _options = options.Value;
        _codeParser = codeParser;
        _logger = logger;
    }

    public string Name => "FileBackendCodeConnector";

    public async Task<IReadOnlyList<Document>> FetchDocumentsAsync(CancellationToken cancellationToken = default)
    {
        var documents = new List<Document>();
        var directory = ResolvePath(_options.BackendPath);

        if (!Directory.Exists(directory))
        {
            _logger.LogWarning("Backend directory not found: {Path}", directory);
            return documents;
        }

        foreach (var file in Directory.EnumerateFiles(directory, "*.cs"))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var content = await File.ReadAllTextAsync(file, cancellationToken);
            var fileName = Path.GetFileName(file);
            var units = _codeParser.Parse(fileName, content, CodeLanguage.CSharp);

            foreach (var unit in units)
            {
                documents.Add(new Document
                {
                    Id = $"backend-{fileName}-{unit.Name}",
                    SourceType = SourceType.BackendCode,
                    Title = unit.Name,
                    Content = unit.Content,
                    Metadata = new Dictionary<string, string>
                    {
                        ["sourceType"] = SourceType.BackendCode.ToString(),
                        ["fileName"] = fileName,
                        ["className"] = unit.Name,
                        ["kind"] = unit.Kind
                    }
                });
            }
        }

        _logger.LogInformation("Loaded {Count} backend code documents from {Path}", documents.Count, directory);
        return documents;
    }

    private static string ResolvePath(string path) => Path.IsPathRooted(path) ? path : Path.GetFullPath(path);
}
