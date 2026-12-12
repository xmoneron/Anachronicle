---
name: testing-strategy
description: >-
  Testing strategy for the Anachronicle project.
  Use this skill when writing unit tests (TU) or integration tests (TI),
  or to understand the project's testing conventions.
---

# Testing Strategy — Anachronicle

## Principles

**Surgical approach**: test what is stable, pure, and critical.
Mirror the Golden Path (`Application/Tasks/Commands/TaskInitialize/` and its corresponding unit/integration tests).

## Unit Tests (TU)

- **Target**: isolated domain logic, handlers, validators, and pure helpers (no external I/O)
- **Characteristics**: fast, deterministic, in-memory only
- **Project location**: `test/Anachronicle.Tests.Unit`
- **Naming conventions**:
  - Class: `<TestedClass>Tests`
  - Method: `<Method>_<Scenario>_<ExpectedResult>`
  - Example: `TaskInitializeCommandHandler_ValidInput_CreatesTask()`

## Integration Tests (TI)

- **Target**: end-to-end vertical slices (MCP tools, REST controllers, SignalR hubs, EF Core + PostgreSQL)
- **Characteristics**: real PostgreSQL container via `Testcontainers.PostgreSql` and `CustomWebApplicationFactory`
- **Project location**: `test/Anachronicle.Tests.Integration`
- **Naming conventions**:
  - Class: `<TestedFlow>IntegrationTests`
  - Method: `<Flow>_<Scenario>_<ExpectedResult>`

## When to write tests

- ✅ Domain entities, parsers, `Result` / validation rules, and CQRS handlers
- ✅ MCP tool wiring, HTTP endpoints, SignalR notifications, and EF Core PostgreSQL persistence
- ✅ Identified regressions (one bug = one test)
- ❌ Trivial DTOs, DI registration boilerplate, or pure pass-throughs

## Stack & Commands

- Test framework: `xUnit`
- Assertions: `AwesomeAssertions`
- Mocking / In-memory: `NSubstitute`, `Microsoft.EntityFrameworkCore.InMemory` (TU only)
- Integration DB: `Testcontainers.PostgreSql` + `Npgsql.EntityFrameworkCore.PostgreSQL`
- Command: `DOTNET_CLI_HOME=.dotnet dotnet test` *(always prefix with `DOTNET_CLI_HOME=.dotnet` in the sandbox)*
