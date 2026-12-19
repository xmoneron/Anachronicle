# Anachronicle

> .NET 10 MCP server, REST API, and Blazor Dashboard for persistent context management, non-linear activity tracking, and chronological journaling across multi-agent AI workflows.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/) & [Docker Compose](https://docs.docker.com/compose/)

## Quick Start

### Option 1 — Docker Compose (All-in-One)

```bash
docker compose up --build
```

| Service | URL / Port | Notes |
|---|---|---|
| **API + MCP Server** | `http://localhost:5050` | MCP endpoint: `http://localhost:5050/mcp` · Skills: `http://localhost:5050/skills` |
| **Blazor Dashboard** | `http://localhost:5001` | Live real-time UI via SignalR |
| **PostgreSQL** | `localhost:5433` | Database `anachronicle` (`postgres` / `postgres` by default) |

### Option 2 — Local .NET CLI

Start PostgreSQL (on port `5432` to match `appsettings.json`, or update `ConnectionStrings__DefaultConnection`), then run:

```bash
# Build & verify formatting
DOTNET_CLI_HOME=.dotnet dotnet format --verify-no-changes
DOTNET_CLI_HOME=.dotnet dotnet build

# Run unit & integration tests (integration tests use Testcontainers PostgreSQL)
DOTNET_CLI_HOME=.dotnet dotnet test

# Run API (default http://localhost:5000)
DOTNET_CLI_HOME=.dotnet dotnet run --project src/Anachronicle.Api

# Run Blazor Dashboard (default http://localhost:5001)
DOTNET_CLI_HOME=.dotnet dotnet run --project src/Anachronicle.Dashboard
```

## Connecting an AI Agent (MCP)

Point your IDE or MCP client to the Streamable HTTP endpoint:

- **Docker**: `http://localhost:5050/mcp`
- **Local**: `http://localhost:5000/mcp`

To give your AI agent the Anachronicle workflow skill, download and extract the packaged skill bundle into `.agents/skills/anachronicle-mcp/`:

- `GET http://localhost:5050/skills` (index)
- `GET http://localhost:5050/skills/anachronicle-mcp.zip`

## Project Structure

- `src/Anachronicle.Contracts` — Shared REST/SignalR DTOs, string-serialized enums (`WorkItemStatus`, `WorkItemType`), and `IWorkItemsClient`
- `src/Anachronicle.Client` — Reusable typed HTTP clients (`IWorkItemClient`, `IApiHealthClient`) and opt-in SignalR client (`IWorkItemRealtimeClient`)
- `src/Anachronicle.Api` — ASP.NET Core REST API (`/api/work-items`), SignalR Hub (`/hubs/work-items`), MCP Server (`/mcp`), EF Core + PostgreSQL
- `src/Anachronicle.Dashboard` — Blazor InteractiveServer Dashboard consuming `Anachronicle.Client`
- `test/Anachronicle.Tests.Unit` — xUnit + NSubstitute unit tests
- `test/Anachronicle.Tests.Integration` — WebApplicationFactory + Testcontainers PostgreSQL integration tests
- `docs/` — Coding rules, user/technical stories (`docs/user-stories/`), and frontend design spec (`docs/designs/`)
- `docker/` — Dockerfiles & Compose stack

## License

Private license.
