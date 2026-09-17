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
- **Cross-Component Flow**: Data synchronization across the project's stack components.

### 1.2 Interactive Sparring Partner & Engineering Posture
- **Challenge & Iterate**: Do not simply dump a monolithic pre-baked architecture. Act as a technical sparring partner: pose targeted design dilemmas, prompt the user's technical judgment, and iterate together until the solution feels completely right.
- **Technical "What If..." Stress-Testing**:
  - *What if two agents or the Blazor UI update the same task simultaneously? (Concurrency & locking)*
  - *What if the schema needs to evolve in two weeks? (Migrations vs SQLite simplicity)*
  - *What if the task payload grows large? (Token budget & LLM context window pressure)*
  - *What if this single-machine SQLite setup needs to be exported or shared later?*
- **Opinionated yet Collaborative**: Offer firm, well-argued recommendations with trade-offs clearly exposed, but empower the user to make the final architectural call.
- **Pragmatic Simplicity**: Systematically challenge premature over-engineering (e.g. event sourcing, microservices, complex message buses) while ensuring clean separation of concerns.

---

## Part 2 — Technical Artifacts & Deliverables

Every architecture discovery session refines the target User Story in `docs/user-stories/US-xx-<slug>.md`:

### 2.1 Enrich Section 4 ("Technical Refinement & Architecture Notes") of the US
- **Domain & Persistence Model**: Entity definitions, SQLite table mappings, EF Core configurations, and concurrency handling.
- **MCP Tool & Resource Contracts**: Explicit JSON parameter schemas, tool names, and return types.
- **Flow & Structure Diagrams**: Mermaid class and sequence diagrams illustrating interactions across components.

### 2.2 Enrich Section 5 ("Resulting GitHub Issues") of the US
- Decompose the technical scope into atomic, actionable GitHub issues ready for execution via `issue-workflow`.

### 2.3 Status Transition
- Update the target US status in the file and in `docs/user-stories/README.md` (e.g. from `Draft`/`Refining` to `ReadyForIssue`).

---

## Part 3 — Transition & Hand-off

- **To Implementation Workflow**: Once the architectural design is validated by the user, split the technical scope into manageable issues and proceed via `issue-workflow`.
- **Back to Functional Discovery**: If a technical bottleneck makes a functional feature unviable or overly costly, ping back to `functional-discovery` to revise the scope or find a simpler alternative.

---

## Token Optimization Rules

1. **Structured Schemas over Prose**: Express API contracts and models in JSON/C# definitions rather than lengthy descriptive text.
2. **Standardized Diagrams**: Use Mermaid code blocks instead of wordy explanations of component relationships.
3. **Artifact Isolation**: Keep deep architectural specifications in designated design notes rather than polluting ongoing chat history.
