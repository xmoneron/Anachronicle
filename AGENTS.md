# Anachronicle — Project Rules

## Absolute Rule

**No code or file modification shall be made without the user's explicit approval
and prior review.** This applies to ALL files without exception, including:
- Creating new source files
- Modifying existing files
- Deleting files
- Project configuration changes (.csproj, .sln, etc.)
- Agent configuration files (.agents/, skills, rules)
- Any other file in the repository

The only exceptions are:
- Antigravity artifacts (plans, analyses, walkthroughs) stored in the agent's
  brain directory

## Communication

- **Always respond in French** to the user.
- All code, comments, variable names, and documentation must be written **in English**.

## Workflows

The project is organized around two distinct modes: **Exploration & Analysis**
and **Feature Implementation**.

### 1. Exploration & Analysis Workflow (no issue required)

This mode is dedicated to open questions, functional analysis, technical audits,
and architectural reflection. It is powered by two specialized skills:
- **`functional-discovery`**: Use for business requirements, ideation, user scenarios, Socratic challenge, and User Story framing.
- **`architecture-discovery`**: Use for technical design, MCP contracts, EF Core/SQLite schemas, and architectural viability.
- **Bridge**: Seamlessly transition from `functional-discovery` to `architecture-discovery` whenever a functional idea introduces significant architectural complexity.

- **Trigger**: A question, a functional analysis request, or a reflection on
  code structure from the user.
- **Scope**: Read-only access to the codebase, diagnostics, exploring
  alternatives, schemas, and technical notes. No project files are modified.
- **Deliverables**: Discussion synthesis or artifacts (analysis, diagrams,
  comparisons).
- **GitHub Issue (Optional)**: If the analysis leads to an implementation
  decision, a GitHub Issue is created to formalize the need and transition to
  the implementation workflow.

### 2. Feature Implementation Workflow (driven by GitHub Issue)

This mode applies whenever code or configuration in the project needs to be
added, modified, or deleted. It is governed by the **`issue-workflow`** skill and **`testing-strategy`** skill.

- **Mandatory trigger**: A validated **GitHub Issue**.
- **Execution cycle**:
  1. **GitHub Issue** → Mandatory starting point
  2. **Impact Analysis** → Produced by the agent (artifact), reviewed by the user
  3. **Implementation Plan** → Detailed file-by-file plan, submitted for explicit approval
  4. **Development** → Strict execution according to the approved plan
  5. **Tests** → Unit tests (TU) + Integration tests (TI)
  6. **Verification** → Build, tests, walkthrough

## Project

- **Name**: Anachronicle
- **Mission**: MCP server providing persistent context, non-linear activity tracking, and daily logging for multi-agent workflows.
- **Stack**: .NET MVC API, ModelContextProtocol, Docker, SQLite, Blazor (Dashboard Frontend)
- **Repository**: GitHub — Anachronicle
- **Code language**: English (code, comments, variables, documentation)
- **Communication language**: French (agent responses)

### Project Structure

- `src/` — Application source code
- `test/` — Unit tests and integration tests
- `docker/` — Docker build targets and configuration
