# Anachronicle — Project Rules

## Absolute Rule

**No repository file may be created, modified, or deleted without explicit user approval and prior review.**
Exceptions:
- Antigravity artifacts (agent brain directory)
- Untracked working files inside `.ai/`

## Language & Tone

- **User communication, Antigravity artifacts & working drafts (`.ai/` — e.g., `arch.md`, `plan.md`)**: French, concise and direct (no filler).
- **Code, comments, repo docs (`docs/`), identifiers**: English.

## Project Context

- **Mission**: .NET 10 MCP server & API for persistent context, non-linear activity tracking, and daily logging across AI agents.
- **Stack**: ASP.NET Core MVC API, ModelContextProtocol, EF Core + PostgreSQL, Blazor (Dashboard), Docker.
- **Branching**: 1 User Story = 1 dev branch. Working drafts live in `.ai/us-xx/`.
- **Golden Path**: For new vertical slices (commands/queries/MCP tools/tests), mirror `Application/Tasks/Commands/TaskInitialize/` and its unit/integration tests.
- **Context Hygiene**: Never read `docs/designs/dashboard_mockup.html` in full. Use `docs/designs/FRONTEND_CADRAGE_SPEC.md` or targeted `grep` queries instead.

### Structure

- `src/Anachronicle.Api` — MCP server + API
- `src/Anachronicle.Dashboard` — Blazor Dashboard
- `test/Anachronicle.Tests.Unit` / `test/Anachronicle.Tests.Integration` — Tests
- `docker/` — Dockerfiles & compose

## Workflows

### 1. Discovery (read-only on repo)
- `functional-discovery`: Requirements, scenarios, Socratic challenge, US framing (`docs/user-stories/US-xx.md`).
- `dev-arch`: Contract-first C# design and technical sparring → writes `.ai/us-xx/arch.md`.
- **US Review Gate**: Any edit to `docs/user-stories/US-xx.md` requires a full rendered preview and explicit user sign-off.

### 2. Implementation (1 branch = 1 US)
- `dev-plan`: Converts contracts into a Rolling Wave commit plan → writes `.ai/us-xx/plan.md`.
- `dev-step`: Executes a single Step `X`, verifies build/format/tests, and stops for review & commit.
- `testing-strategy`: Unit & integration testing conventions.

## Commands (Sandbox Constraint)

Always prefix `dotnet` commands with `DOTNET_CLI_HOME=.dotnet` (never use `$HOME` or paths outside the workspace).

- Build: `DOTNET_CLI_HOME=.dotnet dotnet build`
- Format: `DOTNET_CLI_HOME=.dotnet dotnet format --verify-no-changes`
- Test: `DOTNET_CLI_HOME=.dotnet dotnet test`
- Run API: `DOTNET_CLI_HOME=.dotnet dotnet run --project src/Anachronicle.Api`

## Code Style & Mandatory Verification

- `using` directives outside namespace, sorted alphabetically (`System` first).
- File-scoped namespaces (`namespace X;`) everywhere except generated files/migrations.
- Full XML docs (`<summary>`, `<param>`, `<returns>`) on all public/protected members in `src/` (`CS1591` is an error).
- Zero-allocation logging only: `[LoggerMessage]` partial methods in `LogExtensions` (`CA1848`); no direct `_logger.Log*` calls in `src/`.
- Before completing any implementation step, run `format --verify-no-changes`, `build`, and `test`.
