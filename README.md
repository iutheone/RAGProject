# Impact Analysis RAG

Local RAG-based AI Impact Analysis Assistant using .NET 8, Streamlit, Ollama, and Qdrant.

## Architecture

```
Streamlit UI → .NET API → Retrieval (Qdrant + Ollama embeddings) → Ollama LLM (qwen3:8b)
                    ↓
              Background Worker (indexes dummy data on startup)
```

## Quick Start

```bash
docker compose up --build
```

Services:
- **API**: http://localhost:5000
- **Streamlit UI**: http://localhost:8501
- **Qdrant**: http://localhost:6333
- **Ollama**: http://localhost:11434

First startup pulls `nomic-embed-text` and `qwen3:8b` models (may take several minutes).

## Local Development

```bash
dotnet build
dotnet run --project src/ImpactAnalysisRAG.Api
```

Ensure Qdrant and Ollama are running locally with models pulled.

## Example Questions

- What modules are impacted if DiscountService changes?
- Which ticket introduced discount eligibility?
- Explain discount architecture.
- Generate regression test cases.
- Which React components consume OrderController?

## Solution Structure

```
src/
  ImpactAnalysisRAG.Domain          Core entities
  ImpactAnalysisRAG.Application     Use cases, ports, CQRS
  ImpactAnalysisRAG.Connectors      File-based data source connectors
  ImpactAnalysisRAG.CodeParser      Roslyn (C#) + TS/TSX parsing
  ImpactAnalysisRAG.Embedding       Ollama nomic-embed-text
  ImpactAnalysisRAG.LLM             Ollama qwen3:8b
  ImpactAnalysisRAG.VectorStore     Qdrant
  ImpactAnalysisRAG.Retrieval       RAG retrieval pipeline
  ImpactAnalysisRAG.Infrastructure  DI wiring, chunking, indexing
  ImpactAnalysisRAG.Worker          Startup indexing background service
  ImpactAnalysisRAG.Api             REST API (POST /api/chat)
ui/streamlit-app                    Streamlit chat UI
data/                               Dummy tickets, docs, code, SQL
```

## Future Extensibility

Designed for: Azure DevOps connector, Confluence API, Git repos, SQL Server metadata, Neo4j GraphRAG, hybrid search, reranking, multi-repo support.
