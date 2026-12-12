---
name: functional-discovery
description: >-
  Lean functional sparring and User Story framing for Anachronicle.
  Conducts a targeted interview to stress-test workflows and outputs
  docs/user-stories/US-xx-<slug>.md before dev-arch.
---

# Functional Discovery

Challenge functional ideas through a short interactive interview before freezing specs in `docs/user-stories/US-xx-<slug>.md`.

## 1. Sparring & Interview

- **Workflow First**: Resolve user workflows and ergonomics before C# contracts, PostgreSQL schemas, or endpoints.
- **Interactive Decisions**: Use `ask_question` (1–2 key trade-offs per turn) to converge fast instead of writing long prose.
- **Anachronicle Stress-Tests**:
  - *Priority interrupt*: what happens if the user switches context mid-task?
  - *Human fallback*: can the user unblock or override via the Blazor Dashboard with zero LLM tokens?
  - *Multi-IDE / multi-agent*: does hand-off work cleanly across agents without bloating MCP token payloads?
- **Cut Overhead**: Push back immediately on features that add maintenance without clear daily workflow value.

## 2. Output (`docs/user-stories/US-xx-<slug>.md`)

Keep each story compact with these sections:
- Header metadata: `Status` (`Draft` | `Refining`), `Priority`, `Linked Use Cases` (`UC-xx`), `Target Component`
- `## 1. User Story` (*As a... / I want... / So that...*)
- `## 2. Context & Scenarios` (concrete flow)
- `## 3. Acceptance Criteria` (verifiable checklist)
- `## 4. Technical Refinement & Architecture Notes` (`*(To be elaborated with `dev-arch`)*`)

## 3. Gate & Handoff

1. **US Review Gate**: Present a full rendered preview of the US and wait for explicit user approval before writing to `docs/user-stories/`.
2. **Catalog**: Update `docs/user-stories/README.md` (new `UC-xx` if any, and US status).
3. **Handoff**: Transition to `dev-arch` on a dedicated `us-xx` branch once the story is validated.
