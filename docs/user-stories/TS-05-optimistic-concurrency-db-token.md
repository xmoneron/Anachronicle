# TS-05: Database-Enforced Optimistic Concurrency

- **Status**: `Draft`
- **Priority**: High
- **Type**: Technical Story (Reliability / Bugfix)
- **Target Component**: `Anachronicle.Api` (Persistence, Mediator Pipeline, MCP Tools, Integration Tests), `.agents/skills/anachronicle-mcp`

---

## 1. Context & Rationale

`UpdateTaskContextCommandHandler` currently checks `lastKnownUpdatedAtUtc` in memory before calling `SaveChangesAsync()` and treats it as optional. Under concurrent execution (e.g., two parallel agent sessions or an agent + Dashboard user), two writers can pass the in-memory check or overwrite `ContextSummary` blindly without having observed the latest state.

Enforcing optimistic concurrency in EF Core / PostgreSQL on `UpdatedAtUtc`, translating `DbUpdateConcurrencyException` globally into an actionable `Error.Conflict`, and requiring `lastKnownUpdatedAtUtc` on `task_update_context` prevents silent overwrites with minimal overhead.

---

## 2. Design Decisions (Agreed)

- **Concurrency token (`UpdatedAtUtc`)**: Configure `IsConcurrencyToken()` on `TaskRecord.UpdatedAtUtc` — zero EF Core migration required, works identically on PostgreSQL and EF Core InMemory, and matches the realistic risk profile (parallel sessions seconds/minutes apart rather than sub-microsecond collisions).
- **Global `ConcurrencyBehavior`**: Add a Mediator `IPipelineBehavior` (mirroring `ValidationBehavior`) that catches `DbUpdateConcurrencyException` on any command returning `Result` / `Result<T>` and returns an actionable `Error.Conflict("Task.ConcurrencyConflict", ...)` instructing the caller to refresh via `task_get` and retry.
- **Mandatory `lastKnownUpdatedAtUtc` on `task_update_context`**: Make `lastKnownUpdatedAtUtc` required (non-nullable) on `task_update_context` so agents must observe the latest `updated` timestamp (`task_get`, `task_initialize`, or their previous mutation) before replacing `ContextSummary`.
- **Skill alignment**: Update `anachronicle-mcp/SKILL.md` to document parallel-update conflict handling across all mutations (`task_get` → reconcile → retry) and mandatory `lastKnownUpdatedAtUtc` on `task_update_context`.
- **Out of scope**: Versioning `ContextSummary` history for evolution analysis will be tracked as a separate User Story (`US-06`).

---

## 3. Scope & Acceptance Criteria

- [ ] **AC-1 (EF Core Concurrency Token)**: Mark `TaskRecord.UpdatedAtUtc` as `IsConcurrencyToken()` in `AnachronicleDbContext` (no migration needed).
- [ ] **AC-2 (`ConcurrencyBehavior`)**: Add `ConcurrencyBehavior<TMessage, TResponse>` in `Common/Behaviors/` and register it in `Program.cs` to map `DbUpdateConcurrencyException` to `Error.Conflict("Task.ConcurrencyConflict", ...)` with a clear agent-facing retry instruction.
- [ ] **AC-3 (Mandatory `lastKnownUpdatedAtUtc`)**: Make `LastKnownUpdatedAtUtc` required on `UpdateTaskContextCommand` and `TaskTools.UpdateTaskContext` (validated via `UpdateTaskContextCommandValidator`), and apply it to the EF Core original value / conflict check.
- [ ] **AC-4 (MCP Skill Update)**: Update `anachronicle-mcp/SKILL.md` (and `ServerInstructions` in `Program.cs` if needed) so agents know how to handle parallel-update conflicts (`task_get` → merge → retry).
- [ ] **AC-5 (Tests)**: Add unit tests for `ConcurrencyBehavior` and updated `UpdateTaskContext` validator/handler, plus a PostgreSQL integration test proving two concurrent updates on the same task result in `Error.Conflict` instead of silent overwrite.
- [ ] **AC-6 (Verification)**: `dotnet format --verify-no-changes`, `dotnet build`, and `dotnet test` pass cleanly.
