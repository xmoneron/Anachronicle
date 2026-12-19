---
name: anachronicle-mcp
description: >-
  Workflow and token-efficient conventions for AI agents using the Anachronicle MCP server
  to track work items, update ContextSummary safely, and journal progress notes.
---

# Anachronicle MCP Usage Guide

Use Anachronicle to preserve context across sessions, interrupts, and agent hand-offs without bloating your token budget.

## 1. Discovery, Initialization & Resumption

1. Call `work_item_list_active` first to see active work items without loading full contexts.
2. To create a new work item or sub-item, call `work_item_initialize` with a `command` object:
   - `{ command: { title, objective, type?, context?, initialTodos?, parentWorkItemId? } }` (`type`: `Development`, `Analysis`, or `General`).
3. To resume or inspect an existing work item, call `work_item_get(workItemId)` (accepts `WRK-1`, `#1`, or `1`).
   - Read `Objective`, `Context`, `Todos` (each item exposes `[#id]`), `Sub-items`, and `**Notes**: N`.
   - Note the exact ISO-8601 UTC `**Updated**` timestamp for safe context updates.

## 2. Live Execution & Todo Tracking

- Transition lifecycle status as you work:
  - `work_item_update_status(workItemId, "InProgress")` when starting.
  - `work_item_update_status(workItemId, "Paused")` or `"Blocked"` on an interrupt.
  - `work_item_update_status(workItemId, "Completed")` when all acceptance criteria are satisfied.
- Toggle checklist items using their `[#id]` from `work_item_get`:
  - `work_item_update_todo(workItemId, todoId, true)`
- Append newly discovered follow-up actions:
  - `work_item_add_todo(workItemId, description)`

## 3. Progressive Disclosure: `ContextSummary` + `[note #id]`

Keep `ContextSummary` **concise** (current state, key decisions, next steps) and store detailed investigation logs, stack traces, or long analyses in the activity journal:

1. Append detailed entries with `work_item_add_note(workItemId, content, author?)` (returns `[#id]` and the new `updated` timestamp).
2. Cite those note IDs directly in `ContextSummary` (e.g. `Switched to projection expression [note #12]`).
3. Only call `work_item_list_notes(workItemId, limit?, offset?)` when you actually need the detailed history behind a `[note #id]` reference:
   - `limit` accepts `1–100` and defaults to the `20` most recent notes (returned in chronological order).
   - If the response indicates more older notes exist, increment `offset` (e.g., `offset: 20`) to paginate backwards.

## 4. Safe Concurrent Updates (`lastKnownUpdatedAtUtc`)

When refreshing `ContextSummary` via `work_item_update_context(workItemId, contextSummary, lastKnownUpdatedAtUtc?)`:

- Pass the latest ISO-8601 UTC `Updated` timestamp you observed — either from your last `work_item_get` **or** from your own most recent mutation (`work_item_add_note`, `work_item_update_todo`, `work_item_add_todo`, `work_item_update_status`) on that work item, since every mutation advances `Updated`.
- If another agent modified the work item in the meantime, Anachronicle rejects the overwrite with a concurrency conflict error (`Work item '...' was modified at ...`) so you can re-read `work_item_get` and merge instead of clobbering their work.
