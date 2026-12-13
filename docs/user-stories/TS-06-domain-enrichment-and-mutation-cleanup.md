# TS-06: Domain Model Enrichment, Domain Events & Backend Cleanup

- **Status**: `Draft`
- **Priority**: Medium
- **Type**: Technical Story (Refactoring / Maintainability)
- **Target Component**: `Anachronicle.Api` (Domain, Application, Mediator Pipeline, MCP, Persistence), Tests

---

## 1. Context & Rationale

Task mutation invariants (`UpdatedAtUtc`, `CompletedAtUtc`, todo toggling, default note author) and SignalR event publishing are currently duplicated across 6 command handlers, while `TaskRecord` remains an anemic property bag with public setters. In addition, several small inconsistencies and dead code artifacts accumulated across US-01 to US-03:
- Duplicate `TaskId` / status validation between FluentValidation validators and handlers (and handler coupling to `UpdateTaskStatusCommandValidator.TryParseStatus`).
- `"TSK-"` prefix formatting duplicated in 5 places and `"0.1.0"` hardcoded in 4 places.
- Duplicated error construction in `McpResultExtensions` and near-identical SignalR notification handlers.
- Unused `ServerDiagnosticRecord` / `DiagnosticRecords` table in `AnachronicleDbContext`.
- Post-commit SignalR broadcasts forwarding the caller's `CancellationToken` instead of `CancellationToken.None`.
- Default notes pagination limit (`20`) applied in `TaskTools` instead of the query/handler, causing REST `GET /api/tasks/{id}/notes` to return unbounded notes.

---

## 2. Design Decisions (Agreed)

- **Pragmatic DDD encapsulation on `TaskRecord`**: Add `TaskRecord.Create(...)` factory and domain behavior methods (`ChangeStatus`, `AddTodo`, `ToggleTodo`, `UpdateContext`, `AddNote`) with `private set` on mutable state properties (`Status`, `ContextSummary`, `UpdatedAtUtc`, `CompletedAtUtc`, etc.) so invariants are enforced at compile time. Migrate existing test instantiations (68 sites across 16 test files) cleanly via a shared `TaskRecordTestBuilder`.
- **Domain Events + Mediator `DomainEventsBehavior`**: Record domain events (`TaskCreated`, `TaskUpdated`) on `TaskRecord` inside its domain methods, and dispatch them via a Mediator `DomainEventsBehavior` after the handler succeeds (`Result.IsSuccess`) by draining tracked entities from `AnachronicleDbContext.ChangeTracker`. Removes `IPublisher` from all mutation handlers and makes missed SignalR broadcasts impossible.
- **Targeted EF Core query extension**: Add `FindForUpdateAsync(taskId, ct)` returning `Result<TaskRecord>` to remove the repeated ID-parse + `Include(Todos)` + `NotFound` boilerplate across mutation handlers while keeping `SaveChangesAsync` explicit and slices independent (no abstract base handler).
- **Single source of parsing, version & defaults**: Move status parsing to the Domain layer alongside `TaskIdParser`, add `TaskIdParser.Format(int id)`, centralize `<Version>` in `Directory.Build.props`, and apply the default notes limit (`20`) inside `GetTaskNotesQuery`/handler.
- **SignalR & MCP deduplication + dead code removal**: Extract a private error helper in `McpResultExtensions`, merge `TaskCreatedSignalRHandler` and `TaskUpdatedSignalRHandler` into a single broadcaster passing `CancellationToken.None`, and drop the unused `ServerDiagnosticRecord` table via an EF Core migration.

---

## 3. Scope & Acceptance Criteria

- [ ] **AC-1 (Encapsulated `TaskRecord` Domain Model)**: Add `TaskRecord.Create(...)` and domain methods (`ChangeStatus`, `AddTodo`, `ToggleTodo`, `UpdateContext`, `AddNote`) with `private set` on mutable properties; add a `TaskRecordTestBuilder` and migrate existing test instantiations.
- [ ] **AC-2 (Domain Events & `DomainEventsBehavior`)**: Raise domain events from `TaskRecord` methods, implement and register `DomainEventsBehavior<TMessage, TResponse>` in Mediator, remove `IPublisher` from all task command handlers, and unit-test the behavior.
- [ ] **AC-3 (Handler & Parsing Cleanup)**: Add `FindForUpdateAsync(taskId, ct)` EF extension, move `TryParseStatus` into Domain, add `TaskIdParser.Format(int id)`, and unify validation error codes across handlers/validators.
- [ ] **AC-4 (Deduplication & Defaults)**: Deduplicate `McpResultExtensions` error creation, unify SignalR broadcasting into one broadcaster using `CancellationToken.None`, centralize `<Version>` in `Directory.Build.props`, and enforce default notes page size (`20`) in `GetTaskNotesQuery`/handler so REST and MCP match.
- [ ] **AC-5 (Remove Dead Table)**: Remove `ServerDiagnosticRecord` and `DiagnosticRecords` from `AnachronicleDbContext` with an EF Core migration dropping the table.
- [ ] **AC-6 (Verification)**: `dotnet format --verify-no-changes`, `dotnet build`, and `dotnet test` pass cleanly.
