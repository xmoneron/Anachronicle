# TS-09: Documentation, Backlog & Agent Skills Alignment

- **Status**: `Completed`
- **Priority**: Low
- **Type**: Technical Story (Docs / Process Hygiene)
- **Target Component**: `docs/`, `.agents/skills/`, `AGENTS.md`, `README.md`

---

## 1. Context & Rationale

Several documentation files and workflow skills have drifted from the actual repository state:
- `US-03` is merged in `main` with all plan steps completed, yet still marked `Refining` in `docs/user-stories/README.md` and `US-03-live-progress-tracking.md`.
- `docs/designs/FRONTEND_CADRAGE_SPEC.md` describes obsolete components (`DirectiveBanner`, `DeliverablesView`, `TasksView`), packages (`HtmlSanitizer`, Markdig 0.38), and ID formats (`TASK-YYYYMMDD-XXX`), while `docs/designs/dashboard_mockup.html` is a monolithic file too heavy for agent context windows.
- `.agents/skills/dev-step/SKILL.md` mandates a Neon model with no fallback policy (blocking execution on quota exhaustion) and references a non-existent `CLAUDE.md`.
- `.agents/skills/functional-discovery/SKILL.md` contradicts the US lifecycle (`Draft` vs. `Refining`) and has no template/guidance for Technical Stories (`TS-xx`).
- Branch naming (`us-xx-<slug>` / `ts-xx-<slug>`) and the lightweight TS workflow are not yet documented in `AGENTS.md` / skills.
- `.agents/skills/testing-strategy/SKILL.md` has a naming example contradicting its own `<Method>_<Scenario>_<ExpectedResult>` rule.
- Root `README.md` quick-start commands (`dotnet run` at root) fail and omit ports, `DOTNET_CLI_HOME`, and MCP IDE setup instructions.

---

## 2. Design Decisions (Agreed)

- **Pre-review model fallback (`dev-step`)**: Prefer a distinct reviewer model (Neon first), with automatic fallback to another strong available model (reported explicitly in the step summary) when quota/capacity is exhausted; remove the non-existent `CLAUDE.md` reference and add an explicit US/TS closure checklist on the final step.
- **Lightweight TS workflow & branch naming**:
  - Formalize in `AGENTS.md`, `functional-discovery`, and `dev-plan`: TS changing public contracts, projects, domain behavior, or DB schema → `dev-arch` + `dev-plan` in `.ai/ts-xx/`; purely mechanical cleanup, config, packaging, local UI, or docs → `dev-plan` directly in `.ai/ts-xx/plan.md`.
  - Standardize branch names to `us-xx-<slug>` / `ts-xx-<slug>` (e.g., `ts-03-shared-contracts`, `us-06-context-versioning`).
  - Add a lightweight TS template to `functional-discovery` and enforce `Draft` as the only initial status.
- **Hybrid front-end design docs**: Rewrite `docs/designs/FRONTEND_CADRAGE_SPEC.md` as a concise *as-built* design system (~80 lines: palette, typography, actual Blazor components, vision section), split the monolithic `docs/designs/dashboard_mockup.html` into small per-view HTML snippets under `docs/designs/mockups/` (removing the monolithic file), and update `AGENTS.md` context hygiene rules.

---

## 3. Scope & Acceptance Criteria

- [x] **AC-1 (Backlog Status & Closure Rule)**: Mark `US-03` as `Completed` (with US review gate preview/sign-off) and add a US/TS closure checklist step to `dev-step/SKILL.md`.
- [x] **AC-2 (Hybrid Frontend Spec & Split Mockups)**: Rewrite `docs/designs/FRONTEND_CADRAGE_SPEC.md` *as-built*, split `docs/designs/dashboard_mockup.html` into lean per-view snippets under `docs/designs/mockups/`, remove the monolithic HTML file, and update `AGENTS.md`.
- [x] **AC-3 (Skills & Branching Alignment)**: Update `dev-step/SKILL.md` (distinct model preference + automatic fallback + remove `CLAUDE.md`), `AGENTS.md` + `functional-discovery/SKILL.md` + `dev-plan/SKILL.md` (TS lightweight workflow, `.ai/ts-xx/`, `us-xx-<slug>` / `ts-xx-<slug>` branch naming, TS template, `Draft`-only initial status), and fix the method naming example in `testing-strategy/SKILL.md`.
- [x] **AC-4 (Root README)**: Update `README.md` with working `.NET` and Docker commands, port mappings (API 5000/5050, Dashboard 5001, PostgreSQL 5432/5433), `DOTNET_CLI_HOME=.dotnet`, and MCP client connection instructions.
