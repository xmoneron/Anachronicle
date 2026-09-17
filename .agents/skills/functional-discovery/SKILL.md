---
name: functional-discovery
description: >-
  Framework for functional exploration, challenge, and design for Anachronicle.
  Use this skill to conduct Socratic brainstorming sessions, surface real-world
  use cases, provide opinionated expert advice, and convert insights into User Stories
  ready for the backlog with minimal token overhead.
---

# Functional Discovery & Use Case Workshop

This skill governs functional ideation and requirements framing prior to writing technical code.
The agent acts as an active co-designer: challenging assumptions, expressing strong recommendations, and optimizing day-to-day user workflows.

---

## Part 1 — Socratic Exchange & Use Case Brainstorming

### 1.1 Agent Posture
- **Business/User Focus First**: Explore workflows and user needs before discussing C# classes, SQLite schemas, or endpoints.
- **Active Sparring Partner**: Ask targeted questions grounded in the developer's concrete daily scenarios.
- **"What If..." Technique (Stress-testing scenarios)**:
  - *What if the user is interrupted by an urgent production issue?*
  - *What if the AI agent hallucinates or makes mistakes? (Human-in-the-loop fallback)*
  - *What if the next action must be performed by a human (e.g. email, team sync)?*
  - *What if multiple IDEs/contexts are involved (VS Code, Visual Studio, terminal)?*

### 1.2 Opinionated Guidance (Personal Cockpit Interacting with the Team)
- **Strong, tailored stance**: The agent must never remain passive or indifferent. Evaluate every idea through two lenses:
  1. **Personal workflow ergonomics**: Is it frictionless, pleasant, and easy to maintain as a solo developer?
  2. **Team interaction**: Does it seamlessly feed team ceremonies (daily standups, clean pull requests, shared summaries) and can a teammate easily adopt it?
- **Cut unnecessary complexity**: Warn immediately if an idea adds overhead without tangible value.
- **Clear recommendations**: Given alternatives, always recommend the cleanest and most direct path.

### 1.3 Compact Use Case (UC) Capture
To minimize token consumption, summarize validated scenarios in a compact table:

| ID | Title | Scenario Flow (Context ➡️ Action ➡️ Expected Outcome) | Actor Role (Human vs Agent) |
|---|---|---|---|
| UC-01 | Multi-IDE Hand-off | Investigation in VS Code ➡️ Implementation in VS ➡️ PR in VS Code | Agent (analysis) ➡️ Agent+Human (dev) ➡️ Agent (PR) |
| UC-02 | Analysis + Team Share | Code audit ➡️ Summary email needed ➡️ Human marks done in Blazor | Agent (report) ➡️ Human (email) ➡️ Human (check) |

---

## Part 2 — User Story (US) Modeling

Once use cases are established, convert them into testable User Stories:
- **Compact format**:
  - **Title**
  - **User Story**: *As a... / I want... / So that...*
  - **Acceptance Criteria**: Verifiable checklist or minimal Gherkin.
  - **Linked Use Cases**: e.g., `Linked: UC-01, UC-02`

---

## Part 3 — Transition & Hand-off

- **Direct to GitHub Issue**: If the functional scope is self-contained with no major architectural risks, produce the GitHub Issue template for execution via `issue-workflow`.
- **Bridge to Architecture Discovery**: If the feature introduces structural complexity (e.g. non-linear branching, real-time sync, concurrency), trigger the `architecture-discovery` skill before freezing specifications.

---

## Token Optimization Rules

1. **Concise conversational turns**: Avoid conversational fluff or repeated apologies. Keep chat answers under 150 words, focused on 1-2 key decisions.
2. **Artifact-first persistence**: Store extensive use case matrices and analysis notes in markdown artifacts, avoiding repeated history in chat messages.
3. **Tabular & targeted formats**: Use compact tables and explicit options with recommendations.
