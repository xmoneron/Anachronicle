# US-02: Cross-Agent Context Resumption & Hand-off

- **Status**: `Refining`
- **Priority**: High (Multi-Agent Enabler)
- **Linked Use Cases**: `UC-01`, `UC-03`
- **Target Component**: MCP Server, Context Query API, Blazor Dashboard

---

## 1. User Story

> **As an** AI Agent in a new environment (e.g., Visual Studio after VS Code) or a developer reviewing work in the Dashboard,  
> **I want to** discover non-completed tasks and retrieve the full, high-density context of any task (read-only),  
> **So that** I can resume work seamlessly across agents or inspect task details without manual re-prompting or context loss.

---

## 2. Context & Scenarios

A developer switches from VS Code (where an investigation occurred) to Visual Studio (to run heavy debug sessions or tests), resumes a task paused during a priority interrupt, or needs to inspect a completed task to draft a PR. Both AI agents (via MCP) and humans (via the Blazor Dashboard) need fast, read-only access to the full task context.

### Concrete Scenarios:
1. **Agent Resumption (MCP)**:
   - User opens a new IDE/chat session and says: *"Let's continue on the active bugfix"*.
   - Agent calls `task_list_active()` to see all non-completed tasks, then calls `task_get("TSK-1")`.
   - Anachronicle returns a compact Markdown snapshot containing metadata, objective, `ContextSummary`, todo checklist state, and parent/sub-task links — without mutating task status.
   - Agent formulates its next step based on the retrieved state.
2. **Completed Task Reference (MCP)**:
   - User asks an agent to draft a PR description for a finished task.
   - Agent calls `task_get("TSK-1")` on a `Completed` task and retrieves its full context.
3. **Human Inspection (Blazor Dashboard)**:
   - User clicks a task card on the Dashboard to inspect its full `ContextSummary` (rendered as Markdown), objective, todos, and parent/sub-task links with zero LLM token usage.

---

## 3. Acceptance Criteria

- [ ] **AC-1 (Active Tasks Discovery — MCP)**: Tool `task_list_active` returns all non-completed tasks (`Open`, `InProgress`, `Paused`, `Blocked`) as a lightweight, token-efficient Markdown summary (TaskId, Title, Type, Status, Todo progress count, Parent reference if any, UpdatedAtUtc) without full `ContextSummary`.
- [ ] **AC-2 (Detailed Context Retrieval — MCP)**: Tool `task_get(task_id)` is strictly read-only (no status side-effects), works for **any** task status (including `Completed`), accepts `TSK-x` or numeric IDs, and returns compact structured Markdown containing:
  - Task metadata (`TaskId`, title, type, status, objective, created/updated/completed timestamps, parent and sub-task references if any).
  - Full raw context (`ContextSummary`).
  - Complete list of todos with their status (`Pending`, `Done`).
- [ ] **AC-3 (Error Handling)**: `task_get` (MCP) and `GET /api/tasks/{taskId}` (REST) return clear, actionable errors when `task_id` has an invalid format or does not exist.
- [ ] **AC-4 (Token Efficiency)**: Both MCP tools format output in compact structured Markdown to maximize information density and minimize LLM token overhead.
- [ ] **AC-5 (Task Detail REST API)**: Endpoint `GET /api/tasks/{taskId}` exposes the full task detail payload (same read-only semantics as `task_get`).
- [ ] **AC-6 (Dashboard Detail Modal)**: Clicking a task card in the Blazor Dashboard opens a read-only detail modal displaying metadata, objective, Markdown-rendered `ContextSummary` (sanitized), todo checklist, and parent/sub-task references.

> *Out of scope for US-02*: Progress notes/checkpoints history (deferred to **US-03**).

---

## 4. Technical Refinement & Architecture Notes

*(To be elaborated with `dev-arch`)*

---

## 5. Resulting GitHub Issues

- [ ] #TBD
