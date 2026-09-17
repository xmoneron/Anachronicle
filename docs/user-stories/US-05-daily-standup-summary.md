# US-05: Automated Daily Standup Summary

- **Status**: `Draft`
- **Priority**: High (Daily Value Multiplier)
- **Linked Use Cases**: `UC-04`
- **Target Component**: MCP Server, Standup Reporting Engine, Blazor UI

---

## 1. User Story

> **As a** Developer starting my workday,  
> **I want to** query a structured summary of yesterday's completed work and today's pending items,  
> **So that** I can deliver my daily standup in seconds with zero memory fatigue.

---

## 2. Context & Scenarios

Every morning before the team standup meeting, the developer needs a clear recap of what was accomplished during the previous working day and what is planned for today.

### Concrete Scenario:
1. Developer opens terminal or chat and asks: *"Give me my daily standup summary for yesterday"*.
2. Agent calls MCP tool `task_daily_summary(date: "yesterday")`.
3. Anachronicle aggregates all events between 00:00 and 23:59 UTC of the target day.
4. Output is formatted into standard agile standup sections:
   - **Yesterday**: Completed tasks, checked todos, key milestones.
   - **Today**: Ongoing tasks, remaining todos.
   - **Blockers**: Blocked items or alerts.
5. Developer can paste the markdown directly to Teams/Slack or speak it during the standup.

---

## 3. Acceptance Criteria

- [ ] **AC-1 (MCP Tool Signature)**: `task_daily_summary(date)` accepts a date string (ISO `YYYY-MM-DD` or aliases `"yesterday"`, `"today"`).
- [ ] **AC-2 (Temporal Filtering)**: Accurately filters tasks, todos, and notes completed or created within the requested day.
- [ ] **AC-3 (Standup Format)**: Generates clear markdown sections for Yesterday, Today, and Blockers.
- [ ] **AC-4 (Dashboard Quick-Copy)**: Blazor dashboard includes a dedicated Daily tab with a one-click *"Copy Markdown"* button.

---

## 4. Technical Refinement & Architecture Notes

*(To be elaborated with `architecture-discovery`)*

---

## 5. Resulting GitHub Issues

- [ ] #TBD
