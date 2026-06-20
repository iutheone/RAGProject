namespace ImpactAnalysisRAG.Connectors.Options;

public sealed class ConnectorOptions
{
    public const string SectionName = "Connectors";

    public string TicketsPath { get; set; } = "data/tickets";

    public string ConfluencePath { get; set; } = "data/confluence";

    public string BackendPath { get; set; } = "data/backend";

    public string FrontendPath { get; set; } = "data/frontend";

    public string DatabasePath { get; set; } = "data/database";
}
