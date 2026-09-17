# US-03: Live Progress Tracking & Journaling

- **Status**: `Draft`
- **Priority**: Medium
- **Linked Use Cases**: `UC-01`, `UC-02`
- **Target Component**: MCP Server, Task Journaling API

---

## 1. User Story

> **As an** AI Agent or Developer during execution,  
> **I want to** toggle todo items and append progress notes or discoveries,  
> **So that** the task state accurately reflects reality in real time.

---

## 2. Context & Scenarios

During development, agents validate steps, discover unexpected edge cases, or identify manual follow-up steps (e.g., sending an email or discussing with a teammate).

### Concrete Scenario:
1. Agent completes a unit test refactor.
2. Agent calls `task_update_todo` to mark the item as `Done`.
3. Agent identifies an interface change and calls `task_add_note` to explain why.
4. Agent discovers that an email must be sent to the Product Owner and calls `task_add_todo` to record this pending human step.

---

## 3. Acceptance Criteria

- [ ] **AC-1 (Todo State Toggle)**: MCP tool `task_update_todo(task_id, todo_id, is_completed)` toggles the status of a specific todo item.
- [ ] **AC-2 (Add Todo on the Fly)**: MCP tool `task_add_todo(task_id, description)` dynamically appends a new todo item.
- [ ] **AC-3 (Append Context Note)**: MCP tool `task_add_note(task_id, content, author)` logs an entry in the task's activity journal.
- [ ] **AC-4 (Audit Timestamp)**: All mutations update an `UpdatedAtUtc` field on the parent task.

---

## 4. Technical Refinement & Architecture Notes

*(To be elaborated with `architecture-discovery`)*

---

## 5. Resulting GitHub Issues

- [ ] #TBD
