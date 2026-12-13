---
name: dev-plan
description: >-
  Translates .ai/us-xx/arch.md, .ai/ts-xx/arch.md, a lightweight TS, or committed skeleton code
  into a Rolling Wave plan of compilable, reviewable commits in .ai/<id>/plan.md.
---

# Dev Plan (Rolling Wave)

Produce or update `.ai/us-xx/plan.md` (or `.ai/ts-xx/plan.md`) so every step yields a small, compilable, easy-to-review commit.

## Rules

1. **Source of Truth**:
   - Before Step 1: read `.ai/<id>/arch.md` when present, or `docs/user-stories/TS-xx-<slug>.md` directly for lightweight TSs (cleanup, config, packaging, local UI, docs) that skip `dev-arch`.
   - After Step 1 is committed: trust the **actual committed skeleton code** over `.ai/<id>/arch.md` when expanding later steps.
2. **Step 1 is Always the Walking Skeleton** *(for C# contract/feature stories)*:
   - End-to-end compilable contracts (entities, records, handler/validator stubs, MCP tool signature).
   - Zero complex logic, minimal diff, compiles cleanly so architecture can be validated in code.
3. **Rolling Wave Detail**:
   - **Next active step only**: Detailed (5–8 lines max: Goal, Files to create/modify, Exit criteria).
   - **Remaining steps**: 1-line intent only. Expand each step only after the previous commit is validated.
4. **Penultimate Step is Live E2E Verification (MCP + API)** *(for any story touching API, MCP, Persistence, or Dashboard)*:
   - Include a dedicated E2E smoke/non-regression test plan before `Docs & Closure` where the agent acts as **both an MCP client (`/mcp`) and a REST API client (`/api/*`, `/health`)** against the running server + PostgreSQL.
   - Cover both the story's specific changes and core non-regression flows (`task_initialize` → `task_list_active` → `task_get` → `task_add_todo` / `task_update_todo` → `task_update_context` → `task_add_note` / `task_list_notes` → `task_update_status` + cross-checking REST responses `GET /api/tasks`, `GET /api/tasks/{id}`, `GET /api/tasks/{id}/notes`).
5. **Final Step is Always Docs & Closure**:
   - Every plan MUST end with a final step covering documentation maintenance (`README.md`, `docs/designs/FRONTEND_CADRAGE_SPEC.md` when UI changes, `skills/anachronicle-mcp/SKILL.md` when MCP tools/behavior change, and any other impacted `docs/`) plus story closure (`Completed` in `docs/user-stories/README.md` and the story file, respecting the US Review Gate for `US-xx-*.md`).
6. **Golden Path Alignment**: Structure slices and tests to mirror `Application/Tasks/Commands/TaskInitialize/` and follow `testing-strategy`.

## Output Format (`.ai/<id>/plan.md`)

```markdown
# Plan — US-xx / TS-xx <Title>

- [ ] **Step 1 (Walking Skeleton)**: <1-line goal>
  - **Files**: `<path1>`, `<path2>`
  - **Exit**: `dotnet build` & `dotnet format --verify-no-changes` pass; contracts compile end-to-end.
- [ ] **Step 2**: <1-line intent — e.g., EF Core config & PostgreSQL migration>
- [ ] **Step 3**: <1-line intent — e.g., Handler logic, Validator & Unit tests>
- [ ] **Step 4**: <1-line intent — e.g., MCP Tool wiring & Integration tests>
- [ ] **Step 5 (Live E2E — MCP + API)**: Run end-to-end smoke & non-regression test plan acting as both MCP client (`/mcp`) and REST API client (`/api/*`).
- [ ] **Step 6 (Docs & Closure)**: Update `README.md` and impacted docs (`FRONTEND_CADRAGE_SPEC.md`, `anachronicle-mcp/SKILL.md`, etc.) and mark story `Completed`.
```
