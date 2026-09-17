# US-02: Cross-Agent Context Resumption & Hand-off

- **Status**: `Draft`
- **Priority**: High (Multi-Agent Enabler)
- **Linked Use Cases**: `UC-01`
- **Target Component**: MCP Server, Context Query API

---

## 1. User Story

> **As an** AI Agent in a new environment (e.g., Visual Studio after VS Code),  
> **I want to** retrieve the full, high-density context of an active task,  
> **So that** I can continue development seamlessly without manual user re-prompting or context loss.

---

## 2. Context & Scenarios

A developer switches from VS Code (where an investigation occurred) to Visual Studio (to run heavy debug sessions or tests). The agent in Visual Studio queries Anachronicle to get the active work item.

### Concrete Scenario:
1. User opens a new IDE/chat session and says: *"Let's continue on the active bugfix"*.
2. Agent calls `task_list_active()` to find the work item or `task_get("TSK-1")`.
3. Anachronicle returns the objective, raw context analysis, current todo list state, and any handoff notes.
4. Agent formulates its next step based on the retrieved state.

---

## 3. Acceptance Criteria

- [ ] **AC-1 (Active Tasks Discovery)**: MCP tool `task_list_active` returns all tasks with status `Open` or `InProgress`.
- [ ] **AC-2 (Detailed Context Retrieval)**: MCP tool `task_get(task_id)` returns:
  - Task metadata (ID, title, type, status, objective, created date).
  - Raw context / findings.
  - Complete list of todos with their status (`Pending`, `Done`).
  - History of notes/checkpoints appended so far.
- [ ] **AC-3 (Token Efficiency)**: The return format is structured with high information density, minimizing token consumption for the receiving LLM.

---

## 4. Technical Refinement & Architecture Notes

*(To be elaborated with `architecture-discovery`)*

---

## 5. Resulting GitHub Issues

- [ ] #TBD
