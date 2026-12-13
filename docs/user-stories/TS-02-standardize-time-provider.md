# TS-02: Standardize `TimeProvider` Across API & Tests

- **Status**: `Draft`
- **Priority**: Low
- **Type**: Technical Story (Testability / Determinism)
- **Target Component**: API Handlers, Controllers, MCP Tools, Unit & Integration Tests

---

## 1. Context & Rationale

`TimeProvider` (`TimeProvider.System` registered in `Program.cs`) was introduced during US-03 Step 4 for the new task mutation handlers (`UpdateTodo`, `AddTodo`, `UpdateTaskStatus`, `UpdateTaskContext`). However, earlier components still call `DateTimeOffset.UtcNow` directly, forcing fuzzy `BeCloseTo(...)` assertions in tests instead of deterministic clock control.

### Remaining `DateTimeOffset.UtcNow` call sites in `src/`:
- `src/Anachronicle.Api/Application/Tasks/Commands/TaskInitialize/TaskInitializeCommandHandler.cs`
- `src/Anachronicle.Api/Mcp/Tools/DiagnosticTools.cs`
- `src/Anachronicle.Api/Controllers/HealthController.cs`
- Entity default initializers (`TaskRecord`, `TodoItem`, `TaskNote`) — ensure all creation paths explicitly set timestamps from `TimeProvider`.

---

## 2. Scope & Acceptance Criteria

- [ ] **AC-1 (API Migration)**: Inject `TimeProvider` into `TaskInitializeCommandHandler`, `DiagnosticTools`, and `HealthController`, replacing all direct `DateTimeOffset.UtcNow` calls with `_timeProvider.GetUtcNow()`.
- [ ] **AC-2 (Golden Path Alignment)**: Bring `TaskInitializeCommandHandler` in line with newer command handlers (inject `IPublisher` and `ILogger<TaskInitializeCommandHandler>` with `[LoggerMessage]`, check `TaskIdParser.TryParse` return value, avoid unsafe `Enum.Parse`, and decide whether `task_initialize` should return Markdown like the other MCP tools).
- [ ] **AC-3 (Deterministic Test Clock)**: Add `Microsoft.Extensions.TimeProvider.Testing` (`FakeTimeProvider`) to `Anachronicle.Tests.Unit` (or a shared test `FakeTimeProvider`) and replace duplicated local `FixedTimeProvider` classes and `BeCloseTo(DateTimeOffset.UtcNow, ...)` assertions with exact timestamp assertions.
- [ ] **AC-4 (Verification)**: `dotnet format --verify-no-changes`, `dotnet build`, and `dotnet test` pass with zero direct `DateTimeOffset.UtcNow` calls in API handlers/controllers/tools.
