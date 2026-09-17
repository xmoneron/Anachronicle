# Anachronicle

> Anachronicle is a specialized MCP server built with .NET MVC API using standard APIs, ModelContextProtocol SDK/specifications, Docker, and PostgreSQL. It provides persistent context management, non-linear activity tracking, and daily logging capabilities for multi-agent AI workflows, featuring a user-facing dashboard UI powered by Blazor.

## 📋 Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (recommended version: .NET 10 or higher)
- [Docker](https://www.docker.com/) & [Docker Compose](https://docs.docker.com/compose/)

## 🚀 Quick Start

### Local execution via .NET CLI

```bash
# Restore dependencies
dotnet restore

# Build solution
dotnet build

# Run application
dotnet run
```

### With Docker

```bash
# Build and run containers
docker compose up --build
```

## 🛠 Project Structure

- `src/` — Application source code
- `test/` — Unit tests and integration tests
- `docker/` — Docker build targets and configuration

## 📄 License

Private license.
