---
name: dev-step
description: >-
  Executes a single autonomous commit step (Step X) from .ai/us-xx/plan.md,
  runs verification checks, and stops for human review and commit.
---

# Dev Step Execution

Execute **only** Step `X` from `.ai/us-xx/plan.md` with the smallest, cleanest possible diff.

## Execution Protocol

1. **Minimal Context Load**:
   - Read Step `X` in `.ai/us-xx/plan.md` and track progress via `update_steps` / `update_focus`.
   - For Step 1, read `.ai/us-xx/arch.md`. For Steps 2+, read the actual committed skeleton files as source of truth.
   - Reference the corresponding file in `TaskInitialize` as structural template when creating new slice components.
2. **Architecture Friction Circuit-Breaker**:
   - If a contract flaw, type friction, or EF Core/MCP constraint surfaces (especially during Step 1), **stop immediately**.
   - Report the exact friction in French with a concrete C# counter-proposal and wait for the user's call before proceeding.
3. **Approval Gate**:
   - Respect `AGENTS.md`: present the concise list of planned repo file edits and wait for explicit user approval before writing to `src/`, `test/`, or `docs/`.
4. **Mandatory Verification** (after approved edits):
   - `DOTNET_CLI_HOME=.dotnet dotnet format --verify-no-changes`
   - `DOTNET_CLI_HOME=.dotnet dotnet build`
   - `DOTNET_CLI_HOME=.dotnet dotnet test`
5. **Handoff & Stop**:
   - Mark Step `X` as `[x]` in `.ai/us-xx/plan.md`.
   - Summarize in 3–5 bullet points (files changed, check results, commit-ready) and **stop**. Never auto-start Step `X+1`.
