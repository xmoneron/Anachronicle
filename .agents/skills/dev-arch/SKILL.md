---
name: dev-arch
description: >-
  Contract-first C# architecture design and technical sparring for a User Story.
  Outputs a lean skeleton draft in .ai/us-xx/arch.md. Use before dev-plan.
---

# Dev Arch (Contract-First Design)

Translate `docs/user-stories/US-xx-<slug>.md` (or `TS-xx-<slug>.md`) into concrete, reviewable C# contracts and PostgreSQL/MCP decisions stored in `.ai/<id>/arch.md`.

## 1. Grounding

Inspect only the relevant existing files (`Domain/Entities/`, `AnachronicleDbContext.cs`, `Mcp/Tools/`, and `TaskInitialize`) to stay aligned with the current vertical-slice and `Result` patterns.

## 2. Sparring Posture

- **Code Over Prose**: Express designs through C# signatures (`record`, interfaces, entity diffs, MCP tool signatures) rather than narratives or diagrams.
- **No Premature Implementation**: Do not write method bodies or detailed business logic. Leave implementation details for `dev-step` after the skeleton compiles.
- **Draft-First, Iterate on File**: Always write the initial `.ai/<id>/arch.md` draft immediately using your recommended defaults — never block writing the file on open trade-offs or scope warnings. Surface open decisions and trade-offs alongside the draft so the user can iterate directly on the file.
- **Challenge & Stress-Test**: Explicitly surface key trade-offs in `## Decisions & Trade-offs` and in your reply:
  - Concurrent updates (multiple agents / Blazor UI) → PostgreSQL / EF Core concurrency (`xmin`, constraints).
  - MCP payload token footprint → return only what consuming agents strictly need.
  - Schema evolution → clean EF Core migrations, no over-engineering.
  - **Scope / Size Guardrail**: Estimate the number of impacted files and vertical slices. If the design exceeds **~15–20 impacted files** or **3+ vertical slices**, include a non-blocking scope warning and a split option alongside the draft.

## 3. Output Format (`.ai/us-xx/arch.md`)

Keep the file concise and code-centric with these exact sections:

- `# Arch — US-xx <Title>`
- `## Decisions & Trade-offs`: bullet list of key architectural choices.
- `## C# Contracts Draft (Skeleton Target)`: a single `csharp` code block containing Domain entity additions/changes, Command/Query/Result records, Handler & Validator signatures, and MCP Tool signature & attributes.
- `## Persistence (EF Core / PostgreSQL)`: tables/columns/indexes/concurrency token impact, and `Migration required: Yes / No`.
- `## Open Frictions to Validate in Step 1`: any uncertainty to validate once contracts compile.
