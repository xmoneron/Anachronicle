# US-03: Live Progress Tracking & Journaling

- **Status**: `Completed`
- **Priority**: High
- **Linked Use Cases**: `UC-01`, `UC-02`, `UC-03`
- **Target Component**: MCP Server, Task Journaling API, SignalR Hub, Blazor Dashboard

---

## 1. User Story

> **As an** AI Agent or Developer during execution,  
> **I want to** update task status, refresh the living context summary, manage todo items, and append chronological progress notes,  
> **So that** the task state stays accurate in real time across agents and the Dashboard without bloating MCP token payloads.

---

## 2. Context & Scenarios

During execution, agents transition tasks across lifecycle states (e.g., pausing work during a priority interrupt or marking a task complete), check off steps, discover follow-up actions, update the living `ContextSummary`, and log timestamped decisions in an activity journal that can be inspected on demand.

### Concrete Scenarios:
1. **Live Execution & Journaling (MCP)**:
   - Agent starts work by calling `task_update_status("TSK-1", "InProgress")`.
   - After inspecting `task_get("TSK-1")` (which shows `[#id]` next to each todo), the agent calls `task_update_todo("TSK-1", 4, true)` to mark a step as done.
   - Agent logs a design decision via `task_add_note("TSK-1", "Switched to projection expression to avoid N+1", "Agent")` and adds a manual follow-up via `task_add_todo("TSK-1", "Send summary email to PO")`.
   - Before handing off or pausing (`task_update_status("TSK-1", "Paused")`), the agent refreshes the synthesis via `task_update_context("TSK-1", "...")`.
2. **On-Demand Note Drill-Down (MCP)**:
   - A new agent calls `task_get("TSK-1")`, sees `Notes: 6` in the metadata, and calls `task_list_notes("TSK-1")` only when it needs the detailed chronological history behind a point in `ContextSummary`.
3. **Real-Time Dashboard Visibility (SignalR + Modal)**:
   - While the agent mutates status, todos, context, or notes, the open Blazor Dashboard refreshes live via SignalR (`TaskUpdated`) and displays the read-only notes journal inside `TaskDetailModal`.

---

## 3. Acceptance Criteria

- [x] **AC-1 (Todo State Toggle — MCP)**: Tool `task_update_todo(taskId, todoId, isCompleted)` toggles a specific todo item (`IsCompleted` and `CompletedAtUtc`). `task_get` exposes `[#id]` on each todo item so agents can target items reliably.
- [x] **AC-2 (Add Todo on the Fly — MCP)**: Tool `task_add_todo(taskId, description)` appends a new pending todo item with the next sequential `OrderIndex`.
- [x] **AC-3 (Task Status Transition — MCP)**: Tool `task_update_status(taskId, status)` updates task status (`Open`, `InProgress`, `Paused`, `Blocked`, `Completed`), setting `CompletedAtUtc` when transitioning to `Completed` and clearing it if reopened.
- [x] **AC-4 (Living Context Summary Update — MCP)**: Tool `task_update_context(taskId, contextSummary)` updates the task's `ContextSummary`.
- [x] **AC-5 (Activity Journaling & Progressive Disclosure — MCP)**: Tool `task_add_note(taskId, content, author?)` appends a timestamped note (`author` optional, defaults to `"Agent"`). `task_get` remains token-efficient by reporting only the note count, while `task_list_notes(taskId, limit?)` retrieves the chronological notes journal on demand.
- [x] **AC-6 (Audit Timestamp & SignalR Broadcast)**: Every mutation updates `UpdatedAtUtc` on the parent task and broadcasts a SignalR `TaskUpdated` event.
- [x] **AC-7 (Dashboard Live Sync & Read-Only Notes)**: The Blazor Dashboard reacts to `TaskUpdated` events in real time, and `TaskDetailModal` displays the task's chronological notes journal (read-only).

> *Out of scope for US-03*: Manual UI editing/toggling from the Blazor Dashboard (covered by **US-04**).

---

## 4. Technical Refinement & Architecture Notes

*(Completed — merged in `main` at `010cd0c`.)*
