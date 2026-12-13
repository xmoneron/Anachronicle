---
name: dev-step
description: >-
  Executes a single autonomous commit step (Step X) from .ai/us-xx/plan.md or .ai/ts-xx/plan.md,
  runs verification checks and an automated pre-review, and stops for human review and commit.
---

# Dev Step Execution

Execute **only** Step `X` from `.ai/us-xx/plan.md` (or `.ai/ts-xx/plan.md`) with the smallest, cleanest possible diff.

## Execution Protocol

1. **Minimal Context Load**:
   - **Branch Setup (Step 1 only)**: Check the current Git branch (`git branch --show-current`). If not already on `<id>-<slug>` (matching `docs/user-stories/<ID>-<slug>.md`, lowercase, e.g., `us-04-blazor-dashboard-fallback` or `ts-01-remove-todo-order-index`):
     - If the working tree has unrelated uncommitted changes (excluding `.ai/`), stop and ask the user before switching branches.
     - Otherwise, create and switch to the branch (`git checkout -b <id>-<slug>`, or `git checkout <id>-<slug>` if it already exists) before making any code changes.
   - Read Step `X` in `.ai/<id>/plan.md` and track progress via `update_steps` / `update_focus`.
   - For Step 1, read `.ai/<id>/arch.md` (if present) or `docs/user-stories/<ID>-<slug>.md`. For Steps 2+, read the actual committed skeleton files as source of truth.
   - Reference the corresponding file in `TaskInitialize` as structural template when creating new slice components.
2. **Architecture Friction Circuit-Breaker**:
   - If a contract flaw, type friction, or EF Core/MCP constraint surfaces (especially during Step 1), **stop immediately**.
   - Report the exact friction in French with a concrete C# counter-proposal and wait for the user's call before proceeding.
3. **Live E2E Execution** *(when executing the `Live E2E — MCP + API` step)*:
   - Ensure PostgreSQL and `Anachronicle.Api` are running locally (start the API in background if not already listening, stop it when done).
   - Execute every scenario in the plan by calling **both** the live MCP endpoint (`POST /mcp` JSON-RPC: `initialize`, `tools/list`, `tools/call`) and REST endpoints (`GET /health`, `GET /api/tasks`, `GET /api/tasks/{id}`, `GET /api/tasks/{id}/notes`, etc.), verifying HTTP status codes, payload schemas, and cross-consistency between MCP mutations and REST reads.
   - Report a concise PASS/FAIL matrix in the handoff summary. If any scenario fails, stop and report the exact failure before moving on.
4. **Mandatory Verification** *(when C# / project files changed)*:
   - `DOTNET_CLI_HOME=.dotnet dotnet format --verify-no-changes`
   - `DOTNET_CLI_HOME=.dotnet dotnet build`
   - `DOTNET_CLI_HOME=.dotnet dotnet test`
5. **Automated Pre-Review (Mandatory)** *(when repo code/doc files changed)*:
   - Call `swarm(action: "models", all: true)` to resolve available reviewer models.
   - **Model selection & fallback**: Always spawn the fresh, independent `reviewer` worker on **Neon** first (even if the current agent already runs on Neon — the fresh swarm worker provides an isolated, autonomous review context). Only fall back to another strong available model (e.g., Carbon or Opus) if Neon is unavailable or fails due to quota/capacity, and explicitly report the model used in the handoff summary. Only stop and report if no reviewer model can run.
   - Spawn a read-only `reviewer` worker via `swarm(action: "add", name: "reviewer", model: "<selected-model>", workspace: "inherit")` with a brief instructing it to:
     - Inspect the uncommitted diff (`git status`, `git diff`, and any new untracked files) against Step `X` in `.ai/<id>/plan.md`, `.ai/<id>/arch.md` (when relevant), `AGENTS.md`, and `docs/coding-rules.md` for scope hygiene, bugs/edge cases, and convention compliance.
     - Actively **challenge code quality & readability** like a demanding senior reviewer (never rubber-stamp `LGTM`): flag oversized methods or diffs, indigestible/overly verbose blocks, heavy imperative loops (`foreach` + temp state) that should be clean LINQ, deep nesting, or duplicated logic, and propose concrete reworks with file and line references.
     - Stay strictly read-only (no edits) and report back a concise review covering: (1) files inspected, (2) blocking/high-value issues or `No blocking issues`, and (3) concrete readability/simplification rework suggestions (if any).
   - Wait for `reviewer` to report back, then immediately terminate it with `swarm(action: "kill", name: "reviewer")`.
   - If actionable issues are reported:
     - If an issue exposes a contract or architecture flaw, trigger the **Architecture Friction Circuit-Breaker**.
     - Otherwise, fix the issues automatically (at most 1 fix pass) and re-run **Mandatory Verification** (`format`, `build`, `test`).
6. **Handoff & Stop**:
   - Mark Step `X` as `[x]` in `.ai/<id>/plan.md`.
   - **Final Step Docs & Closure**: If Step `X` is the last step of the story, update `README.md` and any impacted documentation (`docs/designs/FRONTEND_CADRAGE_SPEC.md`, `skills/anachronicle-mcp/SKILL.md`, `docs/coding-rules.md`, etc.), and mark the story `Completed` in `docs/user-stories/README.md` and the story file (respecting the **US Review Gate** preview/sign-off for `US-xx-*.md`).
   - Summarize in 3–5 bullet points (files changed, check results, pre-review model & outcome, commit-ready) and **stop**. Never auto-start Step `X+1`.
