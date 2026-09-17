# US-01: Task Initialization & Context Capture

- **Status**: `Refining`
- **Priority**: High (MVP Foundation)
- **Linked Use Cases**: `UC-01`, `UC-02`, `UC-03`
- **Target Component**: MCP Server, SQLite Persistence, API Domain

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
4. Anachronicle validates the payload, generates a unique readable ID (e.g. `TSK-1`), stores the task and todos in SQLite, and returns a confirmation.

---

## 3. Acceptance Criteria

- [ ] **AC-1 (MCP Tool Signature)**: An MCP tool `task_initialize` is exposed with parameters:
  - `title` (string, required): Short descriptive title.
  - `objective` (string, required): Clear Definition of Done / goal.
  - `type` (string, optional, default: `Development`): `Analysis` | `Development` | `General`.
  - `context` (string, optional): Raw markdown summary of initial findings or constraints.
  - `initial_todos` (array of strings, optional): Ordered list of actionable steps.
  - `parent_task_id` (string, optional): Parent task identifier for sub-tasks or branched tasks.
- [ ] **AC-2 (Persistence)**:
  - Generates a human-friendly readable task ID (e.g., `TSK-1`, `TSK-2`).
  - Stores the task with status `Open` and `CreatedAtUtc = DateTimeOffset.UtcNow`.
  - Stores each initial todo with status `Pending` and sequential order index.
- [ ] **AC-3 (Response Payload)**:
  - Returns structured result including `taskId`, `status`, `todoCount`, and a readable confirmation message.
- [ ] **AC-4 (Validation & Error Handling)**:
  - Rejects empty titles or objectives with meaningful error descriptions.
  - Validates `parent_task_id` if provided (fails gracefully if parent does not exist).

---

## 4. Technical Refinement & Architecture Notes

*(To be elaborated with `architecture-discovery`)*
- **Domain Model**: `TaskRecord`, `TodoItem`.
- **Database**: SQLite table with EF Core configuration.
- **MCP Contract**: Tool name, schema parameters, JSON return format.

---

## 5. Resulting GitHub Issues

*(To be created once refinement is complete)*
- [ ] #TBD: Implement Task domain model and EF Core persistence
- [ ] #TBD: Implement `task_initialize` MCP tool and integration tests
