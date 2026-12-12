# Coding Rules

Conventions for writing and reviewing code in Anachronicle. Mechanical style rules are enforced at build/format time via `.editorconfig` and `Directory.Build.props`; this document captures both the key enforced constraints to get right on the first pass and the design/style conventions the compiler cannot verify.

## Compiler- & Formatter-Enforced Rules

Keep these in mind when authoring C# in `src/` (all warnings are treated as errors):

- **`using` directives**: Placed outside the namespace, sorted alphabetically with `System` directives first; remove unused imports (`IDE0005`).
- **Namespaces**: File-scoped (`namespace X;`) everywhere except generated files and EF Core migrations.
- **XML documentation**: Full `<summary>`, `<param>`, and `<returns>` docs on all `public` and `protected` members in `src/` (`CS1591`).
- **Zero-allocation logging**: Use `[LoggerMessage]` partial methods in `LogExtensions` (`CA1848`); never call `_logger.Log*` directly in `src/`.

## Design & Idiom Conventions

- **Mapping helpers**: Prefer C# extension methods (`this SourceType source`) for entity-to-DTO and result mapping helpers (e.g., `task.ToResponseDto()`).
- **Vertical slices (Golden Path)**: For new commands, queries, MCP tools, and tests, mirror the structure and patterns of `Application/Tasks/Commands/TaskInitialize/` and its unit/integration tests.
- **Naming & language**: All code, comments, XML docs, and identifiers are in English.
