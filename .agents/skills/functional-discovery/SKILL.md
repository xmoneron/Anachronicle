---
name: functional-discovery
description: >-
  Lean functional sparring and User Story / Technical Story framing for Anachronicle.
  Conducts a targeted interview to stress-test workflows and outputs
  docs/user-stories/US-xx-<slug>.md or TS-xx-<slug>.md before dev-arch / dev-plan.
---

# Functional Discovery

Challenge functional ideas through a short interactive interview before freezing specs in `docs/user-stories/US-xx-<slug>.md` (or `TS-xx-<slug>.md` for technical refactoring/hygiene).

## 1. Sparring & Interview

- **Workflow First**: Resolve user workflows and ergonomics before C# contracts, PostgreSQL schemas, or endpoints.
- **Interactive Decisions**: Use `ask_question` (1–2 key trade-offs per turn) to converge fast instead of writing long prose.
- **Anachronicle Stress-Tests**:
  - *Priority interrupt*: what happens if the user switches context mid-task?
  - *Human fallback*: can the user unblock or override via the Blazor Dashboard with zero LLM tokens?
  - *Multi-IDE / multi-agent*: does hand-off work cleanly across agents without bloating MCP token payloads?
- **Cut Overhead**: Push back immediately on features that add maintenance without clear daily workflow value.

## 2. Output Formats

Always create new stories with `Status: Draft` (`Refining` is reserved for `dev-arch`).

### User Story (`docs/user-stories/US-xx-<slug>.md`)
- Header metadata: `Status` (`Draft`), `Priority`, `Linked Use Cases` (`UC-xx`), `Target Component`
- `## 1. User Story` (*As a... / I want... / So that...*)
- `## 2. Context & Scenarios` (concrete flow)
- `## 3. Acceptance Criteria` (verifiable checklist)
- `## 4. Technical Refinement & Architecture Notes` (`*(To be elaborated with \`dev-arch\`)*`)

### Technical Story (`docs/user-stories/TS-xx-<slug>.md`)
- Header metadata: `Status` (`Draft`), `Priority`, `Type`, `Target Component`, optional `Depends On`
- `## 1. Context & Rationale`
- `## 2. Design Decisions (Agreed)` *(after sparring/grill-me)*
- `## 3. Scope & Acceptance Criteria` (verifiable checklist)

## 3. Gate & Handoff

1. **US Review Gate**: Present a full rendered preview of any `US-xx-*.md` edit and wait for explicit user approval before writing to `docs/user-stories/`.
2. **Catalog**: Update `docs/user-stories/README.md` (new `UC-xx` if any, and US/TS entry).
3. **Handoff**: Transition on a dedicated `us-xx-<slug>` or `ts-xx-<slug>` branch to `dev-arch` (or directly to `dev-plan` for lightweight TSs with no public contract/schema changes).
