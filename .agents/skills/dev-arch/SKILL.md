---
name: dev-arch
description: >-
  Contract-first C# architecture design and technical sparring for a User Story.
  Outputs a lean skeleton draft in .ai/us-xx/arch.md. Use before dev-plan.
---

# Dev Arch (Contract-First Design)

Translate `docs/user-stories/US-xx-<slug>.md` into concrete, reviewable C# contracts and PostgreSQL/MCP decisions stored in `.ai/us-xx/arch.md`.

## 1. Grounding

Inspect only the relevant existing files (`Domain/Entities/`, `AnachronicleDbContext.cs`, `Mcp/Tools/`, and `TaskInitialize`) to stay aligned with the current vertical-slice and `Result` patterns.

## 2. Sparring Posture

- **Code Over Prose**: Express designs through C# signatures (`record`, interfaces, entity diffs, MCP tool signatures) rather than narratives or diagrams.
- **No Premature Implementation**: Do not write method bodies or detailed business logic. Leave implementation details for `dev-step` after the skeleton compiles.
- **Challenge & Stress-Test**: Surface key trade-offs before freezing `.ai/us-xx/arch.md`:
  - Concurrent updates (multiple agents / Blazor UI) → PostgreSQL / EF Core concurrency (`xmin`, constraints).
  - MCP payload token footprint → return only what consuming agents strictly need.
  - Schema evolution → clean EF Core migrations, no over-engineering.
  - **Scope / Size Guardrail**: Before freezing `.ai/us-xx/arch.md`, estimate the number of impacted files and vertical slices. If the design exceeds **~15–20 impacted files** or **3+ vertical slices**, explicitly emit a scope warning to the user and propose splitting the User Story into smaller, independent USs before committing to the skeleton.

## 3. Output Format (`.ai/us-xx/arch.md`)

Keep the file concise and code-centric with these exact sections:

- `# Arch — US-xx <Title>`
- `## Decisions & Trade-offs`: bullet list of key architectural choices.
- `## C# Contracts Draft (Skeleton Target)`: a single `csharp` code block containing Domain entity additions/changes, Command/Query/Result records, Handler & Validator signatures, and MCP Tool signature & attributes.
- `## Persistence (EF Core / PostgreSQL)`: tables/columns/indexes/concurrency token impact, and `Migration required: Yes / No`.
- `## Open Frictions to Validate in Step 1`: any uncertainty to validate once contracts compile.
