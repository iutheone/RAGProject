using System.Text.Json;
using ImpactAnalysisRAG.Application.Common.Interfaces;
using ImpactAnalysisRAG.Connectors.Options;
using ImpactAnalysisRAG.Domain.Entities;
using ImpactAnalysisRAG.Domain.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ImpactAnalysisRAG.Connectors;

public sealed class FileTicketConnector : IDataSourceConnector
{
    private readonly ConnectorOptions _options;
    private readonly ILogger<FileTicketConnector> _logger;

    public FileTicketConnector(IOptions<ConnectorOptions> options, ILogger<FileTicketConnector> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public string Name => "FileTicketConnector";

    public async Task<IReadOnlyList<Document>> FetchDocumentsAsync(CancellationToken cancellationToken = default)
    {
        var documents = new List<Document>();
        var directory = ResolvePath(_options.TicketsPath);

        if (!Directory.Exists(directory))
        {
            _logger.LogWarning("Tickets directory not found: {Path}", directory);
            return documents;
        }

        foreach (var file in Directory.EnumerateFiles(directory, "*.json"))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var json = await File.ReadAllTextAsync(file, cancellationToken);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var ticketId = root.TryGetProperty("id", out var idProp) ? idProp.GetString() ?? Path.GetFileNameWithoutExtension(file) : Path.GetFileNameWithoutExtension(file);
            var title = root.TryGetProperty("title", out var titleProp) ? titleProp.GetString() ?? ticketId : ticketId;
            var description = root.TryGetProperty("description", out var descProp) ? descProp.GetString() ?? string.Empty : string.Empty;
            var acceptance = root.TryGetProperty("acceptanceCriteria", out var accProp) ? accProp.GetString() ?? string.Empty : string.Empty;

            documents.Add(new Document
            {
                Id = $"ticket-{ticketId}",
                SourceType = SourceType.Ticket,
                Title = title,
                Content = $"{title}\n\n{description}\n\nAcceptance Criteria:\n{acceptance}",
                Metadata = new Dictionary<string, string>
                {
                    ["sourceType"] = SourceType.Ticket.ToString(),
                    ["fileName"] = Path.GetFileName(file),
                    ["ticketId"] = ticketId ?? string.Empty
                }
            });
        }

        _logger.LogInformation("Loaded {Count} ticket documents from {Path}", documents.Count, directory);
        return documents;
    }

    private static string ResolvePath(string path) => Path.IsPathRooted(path) ? path : Path.GetFullPath(path);
}
