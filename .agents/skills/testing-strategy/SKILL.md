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
Avoid testing glue code or frequently changing elements.

## Unit Tests (TU)

- **Target**: isolated business logic, pure components, no external dependencies
- **Characteristics**: fast, deterministic, no I/O
- **Project location**: `test/*.Tests.Unit`
- **Naming conventions**:
  - Class: `<TestedClass>Tests`
  - Method: `<Method>_<Scenario>_<ExpectedResult>`
  - Example: `DamageCalculator_CriticalHit_DoublesBaseDamage()`

## Integration Tests (TI)

- **Target**: inter-module interactions, complete flows, external integrations
- **Characteristics**: may be slower, may require dependencies
- **Project location**: `test/*.Tests.Integration`
- **Naming conventions**:
  - Class: `<TestedFlow>IntegrationTests`
  - Method: `<Flow>_<Scenario>_<ExpectedResult>`

## When to write tests

- ✅ Stable and critical code (business logic, calculations, game rules)
- ✅ Pure components with no side effects
- ✅ Identified regressions (one bug = one test)
- ❌ Glue code (scene setup, dependency wiring)
- ❌ Rapidly evolving code / prototyping

## Framework and tools

- Test framework: xUnit
- Assertions: FluentAssertions (recommended)
- Mocking: NSubstitute or Moq (when needed)
- Command: `DOTNET_CLI_HOME=.dotnet dotnet test` *(Note: always prefix with `DOTNET_CLI_HOME=.dotnet` in the execution sandbox)*
