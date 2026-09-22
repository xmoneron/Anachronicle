# Anachronicle — Project Rules

## Absolute Rule

**No code or file modification shall be made without the user's explicit approval
and prior review.** This applies to ALL files without exception, including:
- Creating new source files
- Modifying existing files
- Deleting files
- Project configuration changes (.csproj, .sln, etc.)
- Agent configuration files (.agents/, skills, rules)
- Any other file in the repository

The only exceptions are:
- Antigravity artifacts (plans, analyses, walkthroughs) stored in the agent's
  brain directory

## Communication

- **Always respond in French** to the user.
- All code, comments, variable names, and documentation must be written **in English**.

## Workflows

The project is organized around two distinct modes: **Exploration & Analysis**
and **Feature Implementation**.

### 1. Exploration & Analysis (no issue required)

Open questions, functional analysis, technical audits, and architectural
reflection.
- **`functional-discovery`** — Business requirements, ideation, user scenarios,
  Socratic challenge, and User Story framing.
- **`architecture-discovery`** — Technical design, MCP contracts, EF Core/SQLite
  schemas, and architectural viability.
- Transition naturally from one to the other when needed.
- Scope: read-only access to the codebase. No project files are modified.
- Deliverables: discussion synthesis or artifacts (analysis, diagrams,
  comparisons).
- **User Story Review Gate**: Any addition or modification to a User Story file
  (`docs/user-stories/US-xx.md`) must present a full rendered preview in the response
  and explicitly invite the user to comment, adjust, or critique the proposal before freezing.

### 2. Feature Implementation (GitHub Issue required)

All code and configuration changes are driven by a validated **GitHub Issue**.
- **`issue-workflow`** — Full development cycle (analysis → plan → dev → verify).
- **`testing-strategy`** — Testing conventions and strategy (TU + TI).

## Project

- **Name**: Anachronicle
- **Mission**: MCP server providing persistent context, non-linear activity tracking, and daily logging for multi-agent workflows.
- **Stack**: .NET MVC API, ModelContextProtocol, Docker, PostgreSQL, Blazor (Dashboard Frontend)
- **Repository**: GitHub — Anachronicle
- **Code language**: English (code, comments, variables, documentation)
- **Communication language**: French (agent responses)

### Project Structure

- `src/Anachronicle.Api` — MCP server + ASP.NET Core API
- `src/Anachronicle.Dashboard` — Blazor frontend (Dashboard)
- `test/Anachronicle.Tests.Unit` — Unit tests
- `test/Anachronicle.Tests.Integration` — Integration tests
- `docker/` — Docker build targets and configuration

### Commands

> **Important — Execution Sandbox & DOTNET_CLI_HOME**:
> The execution sandbox restricts access to `$HOME` (`/Users/xavier`). Running unconfigured `dotnet` commands fails with:
> `Impossible de déterminer le répertoire de base de l'utilisateur. Définissez la variable d'environnement 'DOTNET_CLI_HOME' pour spécifier le répertoire à utiliser.`
> - **Never** set `DOTNET_CLI_HOME=/Users/xavier` (or any path outside the workspace), as it will be blocked by the sandbox.
> - **Always** prefix every `dotnet` command with `DOTNET_CLI_HOME=.dotnet` (or `DOTNET_CLI_HOME="$(pwd)/.dotnet"`).

- Build: `DOTNET_CLI_HOME=.dotnet dotnet build`
- Format check: `DOTNET_CLI_HOME=.dotnet dotnet format --verify-no-changes`
- Test: `DOTNET_CLI_HOME=.dotnet dotnet test`
- Run API: `DOTNET_CLI_HOME=.dotnet dotnet run --project src/Anachronicle.Api`

## Code Style & Conventions

- **Using Directives**:
  - Directives must always be placed at the very top of the file, outside and before the namespace declaration (`csharp_using_directive_placement = outside_namespace`).
  - Sort alphabetically with `System` directives ordered first (`dotnet_sort_system_directives_first = true`).
- **File-scoped Namespaces**:
  - Always use file-scoped namespace declarations (`namespace Anachronicle.Namespace;`). Block-scoped namespaces are prohibited except for auto-generated files/migrations.
- **XML Documentation**:
  - Complete XML documentation (`<summary>`, `<param>`, `<returns>`) is strictly required on all public and protected types, constructors, methods, and properties in production libraries (`src/`). Missing XML documentation comments (`CS1591`) are treated as build errors.
- **High-Performance Logging**:
  - Direct unoptimized logging calls (`_logger.LogInformation(...)`, `_logger.LogWarning(...)`) are prohibited in production assemblies. Use `[LoggerMessage]` source generator partial extension methods (`CA1848`) in dedicated `LogExtensions` classes to guarantee zero-allocation logging.
- **Mandatory Verification**:
  - Agents must always execute `DOTNET_CLI_HOME=.dotnet dotnet format --verify-no-changes` alongside `DOTNET_CLI_HOME=.dotnet dotnet build` and `DOTNET_CLI_HOME=.dotnet dotnet test` to verify that all code style, formatting, and analyzer rules pass without changes.

