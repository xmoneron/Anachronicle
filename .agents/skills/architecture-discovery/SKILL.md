---
name: architecture-discovery
description: >-
  Technical exploration, system modeling, MCP protocol contracts, and architectural
  feasibility framework for Anachronicle. Use this skill when analyzing technical
  alternatives, database schemas, API/MCP contracts, or architectural trade-offs.
---

# Architecture Discovery & Technical Design

This skill governs technical design, protocol specification, and architectural decisions.
It translates high-level functional requirements into sound, maintainable, and pragmatic engineering structures.

---

## Part 1 — Architectural Analysis

### 1.1 Core Focus Areas
- **Domain Modeling**: Define entities, value objects, domain invariants, and lifecycle states.
- **MCP Protocol Contracts**: Specify tools, schemas, resources, and prompts strictly following MCP standards.
- **Persistence Strategy (SQLite & EF Core)**: Tables, indexing, relationship cascades, timestamps, migrations, and concurrency handling.
- **Cross-Component Flow**: Data synchronization between MCP server, ASP.NET Core API, SQLite, and the Blazor Dashboard.

### 1.2 Agent Posture & Engineering Opinions
- **Pragmatic Simplicity**: Favor direct, testable patterns over enterprise bloat. Avoid premature microservices or excessive layers.
- **Performance & Token Cost**: Design MCP tool returns that provide high information density with low token counts for consuming LLMs.
- **Robustness**: Anticipate concurrency (multiple agents or UI editing the same task), network disconnections, and partial updates.
- **Firm Recommendations**: Never list options without explicitly recommending the best architectural choice and explaining the trade-offs.

---

## Part 2 — Technical Artifacts & Deliverables

When conducting an architectural exploration, produce the following standardized artifacts:

1. **Mermaid Diagrams**:
   - Class diagram for domain models and relationships.
   - Sequence diagram for complex multi-party interactions (e.g. VS Code Agent ➡️ MCP ➡️ SQLite ➡️ Blazor).
2. **MCP Tool Contracts**:
   - Explicit JSON parameter schemas and return types.
3. **Database Schema Changes**:
   - Entity configurations, indexes, and migration considerations.

---

## Part 3 — Transition & Hand-off

- **To Implementation Workflow**: Once the architectural design is validated by the user, split the technical scope into manageable issues and proceed via `issue-workflow`.
- **Back to Functional Discovery**: If a technical bottleneck makes a functional feature unviable or overly costly, ping back to `functional-discovery` to revise the scope or find a simpler alternative.

---

## Token Optimization Rules

1. **Structured Schemas over Prose**: Express API contracts and models in JSON/C# definitions rather than lengthy descriptive text.
2. **Standardized Diagrams**: Use Mermaid code blocks instead of wordy explanations of component relationships.
3. **Artifact Isolation**: Keep deep architectural specifications in designated design notes rather than polluting ongoing chat history.
