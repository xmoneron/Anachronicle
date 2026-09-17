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

## Development Workflow

All development is driven by **GitHub Issues**. The cycle is:

1. **GitHub Issue** → Mandatory starting point
2. **Impact Analysis** → Produced by the agent, reviewed by the user
3. **Implementation Plan** → Detailed, reviewed and approved by the user
4. **Development** → Only according to the approved plan
5. **Tests** → TU (unit tests) + TI (integration tests)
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
