---
name: anachronicle-mcp
description: >-
  Workflow and token-efficient conventions for AI agents using the Anachronicle MCP server
  to track tasks, update ContextSummary safely, and journal progress notes.
---

# Anachronicle MCP Usage Guide

Use Anachronicle to preserve context across sessions, interrupts, and agent hand-offs without bloating your token budget.

## 1. Discovery, Initialization & Resumption

1. Call `task_list_active` first to see active tasks without loading full contexts.
2. To create a new task or sub-task, call `task_initialize` with a `command` object:
   - `{ command: { title, objective, type?, context?, initialTodos?, parentTaskId? } }` (`type`: `Development`, `Analysis`, or `General`).
3. To resume or inspect an existing task, call `task_get(taskId)` (accepts `TSK-1`, `#1`, or `1`).
   - Read `Objective`, `Context`, `Todos` (each item exposes `[#id]`), `Sub-tasks`, and `**Notes**: N`.
   - Note the exact ISO-8601 UTC `**Updated**` timestamp for safe context updates.

## 2. Live Execution & Todo Tracking

- Transition lifecycle status as you work:
  - `task_update_status(taskId, "InProgress")` when starting.
  - `task_update_status(taskId, "Paused")` or `"Blocked"` on an interrupt.
  - `task_update_status(taskId, "Completed")` when all acceptance criteria are satisfied.
- Toggle checklist items using their `[#id]` from `task_get`:
  - `task_update_todo(taskId, todoId, true)`
- Append newly discovered follow-up actions:
  - `task_add_todo(taskId, description)`

## 3. Progressive Disclosure: `ContextSummary` + `[note #id]`

Keep `ContextSummary` **concise** (current state, key decisions, next steps) and store detailed investigation logs, stack traces, or long analyses in the activity journal:

1. Append detailed entries with `task_add_note(taskId, content, author?)` (returns `[#id]` and the new `updated` timestamp).
2. Cite those note IDs directly in `ContextSummary` (e.g. `Switched to projection expression [note #12]`).
3. Only call `task_list_notes(taskId, limit?, offset?)` when you actually need the detailed history behind a `[note #id]` reference:
   - `limit` accepts `1–100` and defaults to the `20` most recent notes (returned in chronological order).
   - If the response indicates more older notes exist, increment `offset` (e.g., `offset: 20`) to paginate backwards.

## 4. Safe Concurrent Updates (`lastKnownUpdatedAtUtc`)

When refreshing `ContextSummary` via `task_update_context(taskId, contextSummary, lastKnownUpdatedAtUtc?)`:

- Pass the latest ISO-8601 UTC `Updated` timestamp you observed — either from your last `task_get` **or** from your own most recent mutation (`task_add_note`, `task_update_todo`, `task_add_todo`, `task_update_status`) on that task, since every mutation advances `Updated`.
- If another agent modified the task in the meantime, Anachronicle rejects the overwrite with a concurrency conflict error (`Task '...' was modified at ...`) so you can re-read `task_get` and merge instead of clobbering their work.
