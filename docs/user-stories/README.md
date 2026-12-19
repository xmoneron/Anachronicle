# Anachronicle — User Stories Index

This directory maintains the source of truth for Anachronicle functional requirements and specifications. Each User Story represents an incremental capability that can be refined and split into one or more GitHub Issues.

---

## 1. Validated Use Cases (UC)

| ID | Title | Scenario Flow | Key Roles |
|---|---|---|---|
| **UC-01** | Multi-IDE Hand-off | Investigation in VS Code ➡️ Implementation in Visual Studio ➡️ PR generation in VS Code | Agent (Analysis) ➡️ Human + Agent (Dev) ➡️ Agent (PR) |
| **UC-02** | Analysis + Human Action | Code audit ➡️ Human needs to send a summary email ➡️ Action checked in Blazor | Agent (Report) ➡️ Human (Email) ➡️ Human (UI check) |
| **UC-03** | Priority Interrupt | Working on Feature A ➡️ Critical bug arrives ➡️ Task A paused, Task B handled, Task A resumed | Human / Agent |
| **UC-04** | Morning Standup Preparation | Morning arrival ➡️ Automated summary of yesterday's completed items + today's pending actions | Agent / Blazor UI |

---

## 2. User Stories Catalog

| ID | File | Title | Status | Linked UCs |
|---|---|---|---|---|
| **US-01** | [`US-01-task-initialization.md`](./US-01-task-initialization.md) | Task Initialization & Context Capture | `Completed` | UC-01, UC-02, UC-03 |
| **US-02** | [`US-02-cross-agent-handoff.md`](./US-02-cross-agent-handoff.md) | Cross-Agent Context Resumption & Hand-off | `Completed` | UC-01, UC-03 |
| **US-03** | [`US-03-live-progress-tracking.md`](./US-03-live-progress-tracking.md) | Live Progress Tracking & Journaling | `Completed` | UC-01, UC-02, UC-03 |
| **US-04** | [`US-04-blazor-dashboard-fallback.md`](./US-04-blazor-dashboard-fallback.md) | Blazor Dashboard & Human Fallback | `Draft` | UC-02 |
| **US-05** | [`US-05-daily-standup-summary.md`](./US-05-daily-standup-summary.md) | Automated Daily Standup Summary | `Draft` | UC-04 |
| **US-06** | [`US-06-context-summary-versioning.md`](./US-06-context-summary-versioning.md) | Context Summary Versioning, Grounding & Evolution History | `Draft` | UC-01, UC-03 |

---

## 3. Technical Stories (Cleanup & Refactoring)

| ID | File | Title | Status |
|---|---|---|---|
| **TS-01** | [`TS-01-remove-todo-order-index.md`](./TS-01-remove-todo-order-index.md) | Remove Redundant `OrderIndex` from `TodoItem` | `Completed` |
| **TS-02** | [`TS-02-standardize-time-provider.md`](./TS-02-standardize-time-provider.md) | Standardize `TimeProvider` Across API & Tests | `Completed` |
| **TS-03** | [`TS-03-shared-contracts-and-client.md`](./TS-03-shared-contracts-and-client.md) | `WorkItem` Domain Rename, Shared Contracts & Typed Client Library | `Completed` |
| **TS-04** | [`TS-04-realtime-client-resilience.md`](./TS-04-realtime-client-resilience.md) | Real-Time SignalR Client Resilience & State Synchronization | `Draft` |
| **TS-05** | [`TS-05-optimistic-concurrency-db-token.md`](./TS-05-optimistic-concurrency-db-token.md) | Database-Enforced Optimistic Concurrency | `Draft` |
| **TS-06** | [`TS-06-domain-enrichment-and-mutation-cleanup.md`](./TS-06-domain-enrichment-and-mutation-cleanup.md) | Domain Model Enrichment & Backend Cleanup | `Draft` |
| **TS-07** | [`TS-07-build-packaging-and-docker-hygiene.md`](./TS-07-build-packaging-and-docker-hygiene.md) | Build, Packaging & Docker Hygiene | `Draft` |
| **TS-08** | [`TS-08-dashboard-readability-and-ux.md`](./TS-08-dashboard-readability-and-ux.md) | Dashboard Component Decoupling, Local Time & Asset Pipeline | `Draft` |
| **TS-09** | [`TS-09-docs-and-skills-alignment.md`](./TS-09-docs-and-skills-alignment.md) | Documentation, Backlog & Agent Skills Alignment | `Completed` |
| **TS-10** | [`TS-10-task-initialize-markdown-output.md`](./TS-10-task-initialize-markdown-output.md) | Align `task_initialize` MCP Output with Compact Markdown Format | `Draft` |

---

## Lifecycle of a User Story
1. `Draft`: Initial concept and high-level acceptance criteria formulated via `functional-discovery`.
2. `Refining`: Contract-first C# design explored via `dev-arch` (`.ai/us-xx/arch.md`).
3. `ReadyForDev`: Contracts validated and Rolling Wave plan prepared via `dev-plan` (`.ai/us-xx/plan.md`).
4. `InDevelopment`: Implemented incrementally on a dedicated `us-xx` branch via `dev-step`.
5. `Completed`: All acceptance criteria and integration tests verified.
