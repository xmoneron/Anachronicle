# US-04: Blazor Dashboard & Human Fallback

- **Status**: `Draft`
- **Priority**: Medium
- **Linked Use Cases**: `UC-02`
- **Target Component**: Blazor Dashboard Frontend, Web API

---

## 1. User Story

> **As a** Developer,  
> **I want to** view active tasks and manually check todos or edit notes in a web UI,  
> **So that** I can unblock stalled agents or mark manual tasks (e.g., "Sent email") with zero LLM tokens.

---

## 2. Context & Scenarios

When an agent misinterprets a step, or when an action is purely human (such as sending an email to a colleague), the developer needs a direct, visual control cockpit without having to craft prompts.

### Concrete Scenario:
1. The developer finishes sending a summary email to the Product team.
2. The developer opens the local Anachronicle Blazor UI.
3. The developer clicks on the checkmark next to *"Send summary email"* in the task card.
4. The database is immediately updated; any subsequent agent query sees the updated state.

---

## 3. Acceptance Criteria

- [ ] **AC-1 (Task Overview)**: Dashboard lists all active tasks with progress indication (e.g., `3/5 todos completed`).
- [ ] **AC-2 (Interactive Checklist)**: Users can directly check/uncheck todos via the web UI.
- [ ] **AC-3 (Manual Override)**: Users can change task status (`Open`, `Paused`, `Completed`, `Blocked`) and add manual notes.
- [ ] **AC-4 (Responsive & Clean)**: Fast local loading backed by the same SQLite database as the MCP server.

---

## 4. Technical Refinement & Architecture Notes

*(To be elaborated with `architecture-discovery`)*

---

## 5. Resulting GitHub Issues

- [ ] #TBD
