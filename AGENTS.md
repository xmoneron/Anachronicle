# Anachronicle — Project Rules

## Language & Tone

- **User communication, Antigravity artifacts & working drafts (`.ai/` — e.g., `arch.md`, `plan.md`)**: French, concise and direct (no filler).
- **Code, comments, repo docs (`docs/`), identifiers**: English.

## Project Context

- **Mission**: .NET 10 MCP server & API for persistent context, non-linear activity tracking, and daily logging across AI agents.
- **Stack**: ASP.NET Core MVC API, ModelContextProtocol, EF Core + PostgreSQL, Blazor (Dashboard), Docker.
- **Branching**: 1 User Story or Technical Story = 1 dev branch (`us-xx-<slug>` or `ts-xx-<slug>`). Working drafts live in `.ai/us-xx/` or `.ai/ts-xx/`.
- **Golden Path**: For new vertical slices (commands/queries/MCP tools/tests), mirror `Application/WorkItems/Commands/WorkItemInitialize/` and its unit/integration tests.
- **Frontend References**: Use `docs/designs/FRONTEND_CADRAGE_SPEC.md` (as-built design system) and targeted per-view snippets in `docs/designs/mockups/`.

### Structure

- `src/Anachronicle.Contracts` — Shared DTOs, enums, and `IWorkItemsClient`
- `src/Anachronicle.Client` — Typed HTTP & opt-in SignalR client library
- `src/Anachronicle.Api` — MCP server + API
- `src/Anachronicle.Dashboard` — Blazor Dashboard
- `test/Anachronicle.Tests.Unit` / `test/Anachronicle.Tests.Integration` — Tests
- `docker/` — Dockerfiles & compose

## Workflows

### 1. Discovery (read-only on repo)
- `functional-discovery`: Requirements, scenarios, Socratic challenge, US/TS framing (`docs/user-stories/US-xx-<slug>.md` or `TS-xx-<slug>.md`, created as `Draft`).
- `dev-arch`: Contract-first C# design and technical sparring → writes `.ai/us-xx/arch.md` or `.ai/ts-xx/arch.md`.
  - **Lightweight TS path**: Technical Stories changing public contracts, projects, domain behavior, or DB schema go through `dev-arch` → `dev-plan`; purely mechanical cleanup, config, packaging, local UI, or docs go directly to `dev-plan` (`.ai/ts-xx/plan.md`).
- **US Review Gate**: Any edit to `docs/user-stories/US-xx.md` requires a full rendered preview and explicit user sign-off.

### 2. Implementation (1 branch = 1 US/TS)
- `dev-plan`: Converts contracts (or a lightweight TS) into a Rolling Wave commit plan → writes `.ai/us-xx/plan.md` or `.ai/ts-xx/plan.md`.
- `dev-step`: Executes a single Step `X`, verifies build/format/tests, runs automated pre-review, and stops for review & commit.
- `testing-strategy`: Unit & integration testing conventions.

## Commands (Sandbox Constraint)

Always prefix `dotnet` commands with `DOTNET_CLI_HOME=.dotnet` (never use `$HOME` or paths outside the workspace).

- Build: `DOTNET_CLI_HOME=.dotnet dotnet build`
- Format: `DOTNET_CLI_HOME=.dotnet dotnet format --verify-no-changes`
- Test: `DOTNET_CLI_HOME=.dotnet dotnet test`
- Run API: `DOTNET_CLI_HOME=.dotnet dotnet run --project src/Anachronicle.Api`

## Code Style & Mandatory Verification

- **Coding Rules**: Before writing or reviewing code, read `docs/coding-rules.md`.
- **Verification**: Before completing any implementation step, run `format --verify-no-changes`, `build`, and `test`.
