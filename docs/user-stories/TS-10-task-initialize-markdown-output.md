# TS-10: Align `task_initialize` MCP Output with Compact Markdown Format

- **Status**: `Draft`
- **Priority**: Low
- **Type**: Technical Story (API Consistency / Token Efficiency)
- **Target Component**: MCP Tools, Markdown Formatting, Unit & Integration Tests, Agent Skills

---

## 1. Context & Rationale

`task_initialize` (introduced in US-01) is the only tool in `TaskTools` still using `Result<T>.ToCallToolResult(...)`, returning both a plain text `Content` message and a duplicated `StructuredContent` JSON payload (`TaskInitializeResult`) without declaring an MCP `outputSchema`.

All 8 other tools in `TaskTools` (`task_list_active`, `task_get`, `task_update_todo`, `task_add_todo`, `task_update_status`, `task_update_context`, `task_add_note`, `task_list_notes`) use `ToMarkdownToolResult(...)` via `ITaskMarkdownFormatter` to return a single, token-efficient Markdown `TextContentBlock` without JSON duplication.

Aligning `task_initialize` on `ToMarkdownToolResult` makes all 9 `TaskTools` consistent, reduces LLM token overhead, and eliminates dead/legacy MCP result-conversion code.

---

## 2. Scope & Acceptance Criteria

- [ ] **AC-1 (Markdown Formatter)**: Add `FormatTaskInitialized(TaskInitializeResult result)` to `ITaskMarkdownFormatter` and implement it in `TaskMarkdownFormatter` using the same compact 1-line Markdown convention as `FormatTodoAdded` / `FormatNoteAdded` (including `TaskId`, `Title`, `Type`, `Status`, `TodoCount`, and ISO-8601 UTC `CreatedAtUtc`).
- [ ] **AC-2 (MCP Tool Alignment)**: Update `TaskTools.InitializeTask` to return `result.ToMarkdownToolResult(_formatter.FormatTaskInitialized)` instead of `ToCallToolResult`.
- [ ] **AC-3 (Dead Code Cleanup)**: Remove `McpResultExtensions.ToCallToolResult<TValue>` (and `TaskInitializeResult.Message` if no longer referenced) if no remaining callers exist.
- [ ] **AC-4 (Tests & Docs)**: Update `TaskToolsTests`, `TaskMarkdownFormatterTests`, `TaskInitializeIntegrationTests` (asserting Markdown text instead of `StructuredContent`), and verify `.agents/skills/anachronicle-mcp/SKILL.md` / `README.md` for any references to `task_initialize` output format.
- [ ] **AC-5 (Verification)**: `dotnet format --verify-no-changes`, `dotnet build`, and `dotnet test` pass cleanly.
