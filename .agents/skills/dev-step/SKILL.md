---
name: dev-step
description: >-
  Executes a single autonomous commit step (Step X) from .ai/us-xx/plan.md,
  runs verification checks and an automated Neon pre-review, and stops for human review and commit.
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
3. **Mandatory Verification**:
   - `DOTNET_CLI_HOME=.dotnet dotnet format --verify-no-changes`
   - `DOTNET_CLI_HOME=.dotnet dotnet build`
   - `DOTNET_CLI_HOME=.dotnet dotnet test`
4. **Automated Pre-Review (Neon — Mandatory)**:
   - Call `swarm(action: "models", all: true)` to resolve the exact Neon model identifier.
   - **Hard requirement**: `reviewer` MUST run on a Neon model. Never omit `model` and never fall back to a non-Neon model; if no Neon model is available (or if it fails due to quota/capacity), **stop and report to the user** instead of substituting another model.
   - Spawn a read-only `reviewer` worker via `swarm(action: "add", name: "reviewer", model: "<neon-model>", workspace: "inherit")` with a brief instructing it to:
     - Inspect the uncommitted diff (`git status`, `git diff`, and any new untracked files) against Step `X` in `.ai/us-xx/plan.md`, `.ai/us-xx/arch.md` (when relevant), and the project instructions (`AGENTS.md` / `CLAUDE.md` and any referenced coding rules) for scope hygiene, bugs/edge cases, and convention compliance.
     - Actively **challenge code quality & readability** like a demanding senior reviewer (never rubber-stamp `LGTM`): flag oversized methods or diffs, indigestible/overly verbose blocks, heavy imperative loops (`foreach` + temp state) that should be clean LINQ, deep nesting, or duplicated logic, and propose concrete reworks with file and line references.
     - Stay strictly read-only (no edits) and report back a concise review covering: (1) files inspected, (2) blocking/high-value issues or `No blocking issues`, and (3) concrete readability/simplification rework suggestions (if any).
   - Wait for `reviewer` to report back, then immediately terminate it with `swarm(action: "kill", name: "reviewer")`.
   - If actionable issues are reported:
     - If an issue exposes a contract or architecture flaw, trigger the **Architecture Friction Circuit-Breaker**.
     - Otherwise, fix the issues automatically (at most 1 fix pass) and re-run **Mandatory Verification** (`format`, `build`, `test`).
5. **Handoff & Stop**:
   - Mark Step `X` as `[x]` in `.ai/us-xx/plan.md`.
   - Summarize in 3–5 bullet points (files changed, check results, Neon pre-review outcome & fixes applied, commit-ready) and **stop**. Never auto-start Step `X+1`.
