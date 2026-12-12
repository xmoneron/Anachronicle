# TS-01: Remove Redundant `OrderIndex` from `TodoItem`

- **Status**: `Draft`
- **Priority**: Low
- **Type**: Technical Story (Cleanup / Simplification)
- **Target Component**: Domain, EF Core Persistence, API DTOs, Dashboard

---

## 1. Context & Rationale

`TodoItem.OrderIndex` was introduced in US-01 to preserve checklist display order. In practice, AI agents only append and toggle todo items (they never reorder them), so PostgreSQL's auto-incrementing `TodoItem.Id` already provides deterministic insertion ordering without computing `MAX(OrderIndex) + 1` or risking duplicate order indexes under concurrent `task_add_todo` calls.

---

## 2. Scope & Acceptance Criteria

- [ ] **AC-1 (Persistence)**: Remove `OrderIndex` from `TodoItem`, `AnachronicleDbContext`, and generate an EF Core migration dropping the `OrderIndex` column from `TodoItems`.
- [ ] **AC-2 (Ordering)**: Order todos exclusively by `Id` across `TaskResponseMapper`, `TaskDetailProjections`, `TaskInitializeCommandHandler`, and `AddTodoCommandHandler`.
- [ ] **AC-3 (Contracts & Dashboard)**: Remove `OrderIndex` from `TodoItemResponseDto`, `AddTodoResult`, `TodoItemViewModel`, `TaskMarkdownFormatter.FormatTodoAdded`, and affected unit/integration tests.
- [ ] **AC-4 (Verification)**: `dotnet format --verify-no-changes`, `dotnet build`, and `dotnet test` pass cleanly.
