---
name: dev-plan
description: >-
  Translates .ai/us-xx/arch.md (or committed skeleton code) into a Rolling Wave
  plan of compilable, reviewable commits in .ai/us-xx/plan.md.
---

# Dev Plan (Rolling Wave)

Produce or update `.ai/us-xx/plan.md` so every step yields a small, compilable, easy-to-review commit.

## Rules

1. **Source of Truth**:
   - Before Step 1: read `.ai/us-xx/arch.md`.
   - After Step 1 is committed: trust the **actual committed skeleton code** over `.ai/us-xx/arch.md` when expanding later steps.
2. **Step 1 is Always the Walking Skeleton**:
   - End-to-end compilable contracts (entities, records, handler/validator stubs, MCP tool signature).
   - Zero complex logic, minimal diff, compiles cleanly so architecture can be validated in code.
3. **Rolling Wave Detail**:
   - **Next active step only**: Detailed (5–8 lines max: Goal, Files to create/modify, Exit criteria).
   - **Remaining steps**: 1-line intent only. Expand each step only after the previous commit is validated.
4. **Golden Path Alignment**: Structure slices and tests to mirror `Application/Tasks/Commands/TaskInitialize/` and follow `testing-strategy`.

## Output Format (`.ai/us-xx/plan.md`)

```markdown
# Plan — US-xx <Title>

- [ ] **Step 1 (Walking Skeleton)**: <1-line goal>
  - **Files**: `<path1>`, `<path2>`
  - **Exit**: `dotnet build` & `dotnet format --verify-no-changes` pass; contracts compile end-to-end.
- [ ] **Step 2**: <1-line intent — e.g., EF Core config & PostgreSQL migration>
- [ ] **Step 3**: <1-line intent — e.g., Handler logic, Validator & Unit tests>
- [ ] **Step 4**: <1-line intent — e.g., MCP Tool wiring & Integration tests>
```
