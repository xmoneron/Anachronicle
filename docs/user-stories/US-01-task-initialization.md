# US-01: Task Initialization & Context Capture

- **Status**: `InProgress`
- **Priority**: High (MVP Foundation & Vertical Slice)
- **Linked Use Cases**: `UC-01`, `UC-02`, `UC-03`
- **Target Components**: MCP Server, PostgreSQL Persistence, CQRS Mediator, ASP.NET Core API, Blazor Dashboard

---

## 1. User Story

> **As an** AI Agent (or Developer),  
> **I want to** initialize a new task with its title, type, objective, raw context, and initial todos,  
> **So that** the task is securely recorded in persistent storage without losing context across sessions, tool restarts, or IDE context switches.

---

## 2. Context & Scenarios

When an agent finishes an initial code investigation or when the developer kicks off a new work item, the findings must be persisted before switching environments or contexts.

### Concrete Scenario:
1. The user asks the agent to investigate an issue or start a feature.
2. The agent analyzes the code and generates a breakdown plan.
3. The agent calls the MCP tool `task_initialize`.
4. Anachronicle validates the payload, generates a unique readable ID (e.g. `TSK-1`), stores the task and todos in PostgreSQL, and returns a confirmation.
5. The user opens the Blazor Dashboard and immediately sees the new task card and its pending todo checklist.

---

## 3. Acceptance Criteria

- [x] **AC-1 (MCP Tool Signature)**: An MCP tool `task_initialize` is exposed with parameters:
  - `title` (string, required): Short descriptive title.
  - `objective` (string, required): Clear Definition of Done / goal (distinct from individual steps).
  - `type` (string, optional, default: `Development`): `Analysis` | `Development` | `General`.
  - `context` (string, optional): Raw markdown summary of initial findings, affected files, or constraints.
  - `initial_todos` (array of strings, optional): Ordered list of actionable steps.
  - `parent_task_id` (string, optional): Parent task identifier for sub-tasks or branched tasks.
- [x] **AC-2 (Persistence & ID Strategy)**:
  - Generates a human-friendly readable task ID (e.g., `TSK-1`, `TSK-2`) backed by an auto-incrementing integer ID in PostgreSQL.
  - Stores the task in `Tasks` with status `Open`, `CreatedAtUtc`, and `UpdatedAtUtc`.
  - Stores each initial todo in `TodoItems` with sequential order index and pending status (`IsCompleted = false`).
- [x] **AC-3 (Response Payload)**:
  - Returns structured result including `taskId`, `title`, `type`, `status`, `todoCount`, and a readable confirmation message.
- [x] **AC-4 (Validation & Error Handling)**:
  - Returns native MCP errors (`isError: true`) without throwing unhandled runtime exceptions via Result Pattern and `ValidationBehavior`.
  - Provides a tolerant `TaskIdParser` accepting formats like `"TSK-1"`, `"tsk-1"`, `"1"`, `"#1"`.
  - Fails gracefully with a clear message if `parent_task_id` does not exist (`Error.NotFound`).
- [ ] **AC-5 (Visual Verification via Dashboard)**:
  - Exposes an API endpoint `GET /api/tasks` returning active tasks with their todos.
  - The Blazor Dashboard displays active task cards with their objective and checklist for end-to-end verification.

---

## 4. Technical Refinement & Architecture Notes

### 4.1 Domain Model & PostgreSQL Schema

```mermaid
classDiagram
    class TaskRecord {
        +int Id PK AutoIncrement
        +string TaskId => "TSK-{Id}"
        +string Title
        +string Type "Analysis | Development | General"
        +string Status "Open | InProgress | Paused | Completed | Blocked"
        +string Objective
        +string? ContextSummary
        +int? ParentTaskId FK
        +DateTimeOffset CreatedAtUtc
        +DateTimeOffset UpdatedAtUtc
        +DateTimeOffset? CompletedAtUtc
    }

    class TodoItem {
        +int Id PK AutoIncrement
        +int TaskRecordId FK
        +int OrderIndex
        +string Description
        +bool IsCompleted
        +DateTimeOffset CreatedAtUtc
        +DateTimeOffset? CompletedAtUtc
    }

    TaskRecord "1" --> "*" TodoItem : HasMany (Cascade Delete)
    TaskRecord "0..1" --> "*" TaskRecord : SubTasks
```

### 4.2 CQRS & MCP Tool Contract

- **Command**: `TaskInitializeCommand` implementing `ICommand<Result<TaskInitializeResult>>`
- **Pipeline**: `ValidationBehavior` executing FluentValidation rules automatically
- **Handler**: `TaskInitializeCommandHandler` persisting to PostgreSQL via EF Core
- **MCP Adapter**: `InitializeTask` in `TaskTools.cs` delegating to `IMediator` and formatting with `ToCallToolResult`
- **Return Type**:
  ```csharp
  public record TaskInitializeResult(
      string TaskId,
      string Title,
      string Type,
      string Status,
      int TodoCount,
      DateTimeOffset CreatedAtUtc,
      string Message);
  ```

### 4.3 REST & Blazor Integration (Issue #5)

- `GET /api/tasks` : Returns active tasks (`Open`, `InProgress`, `Blocked`, `Paused`) with their nested `TodoItems`.
- Blazor Dashboard (`Home.razor` or dedicated `TasksView.razor`) displays task cards with live progress.

---

## 5. Resulting GitHub Issues

- [x] [**#3**](https://github.com/xmoneron/Anachronicle/issues/3): `feat(domain): TaskRecord and TodoItem entities with PostgreSQL EF Core persistence`
- [x] [**#4**](https://github.com/xmoneron/Anachronicle/issues/4): `feat(mcp): task_initialize tool and integration tests`
- [ ] [**#5**](https://github.com/xmoneron/Anachronicle/issues/5): `feat(dashboard): active tasks listing and visual checklist in Blazor UI`
