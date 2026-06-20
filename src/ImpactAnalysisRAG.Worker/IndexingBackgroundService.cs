using ImpactAnalysisRAG.Application.Common.Interfaces;
using ImpactAnalysisRAG.Application.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ImpactAnalysisRAG.Worker;

public sealed class IndexingBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IndexingOptions _options;
    private readonly ILogger<IndexingBackgroundService> _logger;

    public IndexingBackgroundService(
        IServiceScopeFactory scopeFactory,
        IOptions<IndexingOptions> options,
        ILogger<IndexingBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.RunOnStartup)
        {
            _logger.LogInformation("Indexing on startup is disabled.");
            return;
        }

        _logger.LogInformation("Starting background indexing from data root {DataRoot}", _options.DataRootPath);

        // Allow API, Ollama models, and Qdrant to become ready.
        await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);

        const int maxAttempts = 5;
        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var indexingService = scope.ServiceProvider.GetRequiredService<IIndexingService>();
                await indexingService.IndexAllAsync(stoppingToken);
                return;
            }
            catch (Exception ex) when (ex is not OperationCanceledException && attempt < maxAttempts)
            {
                _logger.LogWarning(ex, "Indexing attempt {Attempt} failed. Retrying...", attempt);
                await Task.Delay(TimeSpan.FromSeconds(10 * attempt), stoppingToken);
            }
        }
    }
}
