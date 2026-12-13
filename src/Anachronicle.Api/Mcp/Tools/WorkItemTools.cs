using System.ComponentModel;
using Anachronicle.Api.Application.WorkItems.Commands.AddTodo;
using Anachronicle.Api.Application.WorkItems.Commands.AddWorkItemNote;
using Anachronicle.Api.Application.WorkItems.Commands.UpdateTodo;
using Anachronicle.Api.Application.WorkItems.Commands.UpdateWorkItemContext;
using Anachronicle.Api.Application.WorkItems.Commands.UpdateWorkItemStatus;
using Anachronicle.Api.Application.WorkItems.Commands.WorkItemInitialize;
using Anachronicle.Api.Application.WorkItems.Queries.GetActiveWorkItemsSummary;
using Anachronicle.Api.Application.WorkItems.Queries.GetWorkItemById;
using Anachronicle.Api.Application.WorkItems.Queries.GetWorkItemNotes;
using Anachronicle.Api.Mcp.Extensions;
using Anachronicle.Api.Mcp.Formatting;
using Mediator;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace Anachronicle.Api.Mcp.Tools;

/// <summary>
/// Provides Model Context Protocol (MCP) tools for creating, configuring, and tracking work items.
/// </summary>
[McpServerToolType]
public class WorkItemTools
{
    private const int DefaultNotesPageLimit = 20;

    private readonly IMediator _mediator;
    private readonly IWorkItemMarkdownFormatter _formatter;

    /// <summary>
    /// Initializes a new instance of the <see cref="WorkItemTools"/> class.
    /// </summary>
    /// <param name="mediator">The mediator instance for dispatching CQRS commands and queries.</param>
    /// <param name="formatter">The Markdown formatter for MCP tool responses.</param>
    public WorkItemTools(IMediator mediator, IWorkItemMarkdownFormatter formatter)
    {
        _mediator = mediator;
        _formatter = formatter;
    }

    /// <summary>
    /// Initializes a new work item with its objective, context, and initial todo checklist.
    /// </summary>
    /// <param name="command">The work item initialization command payload.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="CallToolResult"/> containing either the initialized work item payload or error details.</returns>
    [McpServerTool(Name = "work_item_initialize"), Description("Initializes a new work item with its objective, context, and initial todo checklist.")]
    public async Task<CallToolResult> InitializeWorkItem(
        [Description("Work item initialization payload.")] WorkItemInitializeCommand command,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.ToCallToolResult(r => r.Message);
    }

    /// <summary>
    /// Lists all non-completed work items as a compact Markdown summary without full context.
    /// </summary>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="CallToolResult"/> containing the compact Markdown list of active work items.</returns>
    [McpServerTool(Name = "work_item_list_active"), Description("Lists all non-completed work items as a compact Markdown summary without full context.")]
    public async Task<CallToolResult> ListActiveWorkItems(CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetActiveWorkItemsSummaryQuery(), cancellationToken);
        return result.ToMarkdownToolResult(_formatter.FormatActiveList);
    }

    /// <summary>
    /// Retrieves the full read-only context, metadata, todos, and parent/sub-item links for any work item.
    /// </summary>
    /// <param name="workItemId">The work item identifier (e.g. WRK-1, #1, or 1).</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="CallToolResult"/> containing the compact Markdown snapshot of the work item or error details.</returns>
    [McpServerTool(Name = "work_item_get"), Description("Retrieves the full read-only context, metadata, todos, and parent/sub-item links for any work item (e.g. WRK-1 or 1).")]
    public async Task<CallToolResult> GetWorkItem(
        [Description("Work item identifier (e.g. WRK-1, #1, or 1).")] string workItemId,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetWorkItemByIdQuery(workItemId), cancellationToken);
        return result.ToMarkdownToolResult(_formatter.FormatWorkItemDetail);
    }

    /// <summary>
    /// Toggles the completion state of a specific todo item belonging to a work item.
    /// </summary>
    /// <param name="workItemId">The work item identifier (e.g. WRK-1, #1, or 1).</param>
    /// <param name="todoId">The todo item identifier shown as [#id] in <c>work_item_get</c>.</param>
    /// <param name="isCompleted">The target completion state.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="CallToolResult"/> containing the compact Markdown confirmation or error details.</returns>
    [McpServerTool(Name = "work_item_update_todo"), Description("Toggles completion state of a specific todo item (use [#id] from work_item_get).")]
    public async Task<CallToolResult> UpdateTodo(
        [Description("Work item identifier (e.g. WRK-1, #1, or 1).")] string workItemId,
        [Description("Todo item identifier shown as [#id] in work_item_get.")] int todoId,
        [Description("Target completion state (true = completed, false = pending).")] bool isCompleted,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new UpdateTodoCommand(workItemId, todoId, isCompleted), cancellationToken);
        return result.ToMarkdownToolResult(_formatter.FormatTodoUpdated);
    }

    /// <summary>
    /// Appends a new pending todo item to a work item checklist.
    /// </summary>
    /// <param name="workItemId">The work item identifier (e.g. WRK-1, #1, or 1).</param>
    /// <param name="description">The actionable description of the todo item.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="CallToolResult"/> containing the compact Markdown confirmation or error details.</returns>
    [McpServerTool(Name = "work_item_add_todo"), Description("Appends a new pending todo item to a work item checklist.")]
    public async Task<CallToolResult> AddTodo(
        [Description("Work item identifier (e.g. WRK-1, #1, or 1).")] string workItemId,
        [Description("Actionable description of the todo item.")] string description,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new AddTodoCommand(workItemId, description), cancellationToken);
        return result.ToMarkdownToolResult(_formatter.FormatTodoAdded);
    }

    /// <summary>
    /// Transitions a work item to a new lifecycle status.
    /// </summary>
    /// <param name="workItemId">The work item identifier (e.g. WRK-1, #1, or 1).</param>
    /// <param name="status">The target status (Open, InProgress, Paused, Blocked, or Completed).</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="CallToolResult"/> containing the compact Markdown confirmation or error details.</returns>
    [McpServerTool(Name = "work_item_update_status"), Description("Transitions a work item to a new lifecycle status (Open, InProgress, Paused, Blocked, Completed).")]
    public async Task<CallToolResult> UpdateWorkItemStatus(
        [Description("Work item identifier (e.g. WRK-1, #1, or 1).")] string workItemId,
        [Description("Target status: Open, InProgress, Paused, Blocked, or Completed.")] string status,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new UpdateWorkItemStatusCommand(workItemId, status), cancellationToken);
        return result.ToMarkdownToolResult(_formatter.FormatStatusUpdated);
    }

    /// <summary>
    /// Updates the living Markdown context summary of a work item, with optional optimistic concurrency detection.
    /// </summary>
    /// <param name="workItemId">The work item identifier (e.g. WRK-1, #1, or 1).</param>
    /// <param name="contextSummary">The new Markdown context summary.</param>
    /// <param name="lastKnownUpdatedAtUtc">
    /// Optional ISO-8601 UTC <c>Updated</c> timestamp last observed via <c>work_item_get</c>.
    /// If another agent modified the work item since this timestamp, the update is rejected with a concurrency conflict instead of overwriting.
    /// </param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="CallToolResult"/> containing the compact Markdown confirmation or error details.</returns>
    [McpServerTool(Name = "work_item_update_context"), Description("Updates the living Markdown ContextSummary of a work item. Pass lastKnownUpdatedAtUtc (the Updated timestamp from your last work_item_get) to prevent overwriting concurrent updates.")]
    public async Task<CallToolResult> UpdateWorkItemContext(
        [Description("Work item identifier (e.g. WRK-1, #1, or 1).")] string workItemId,
        [Description("New Markdown context summary replacing the previous summary.")] string contextSummary,
        [Description("Optional ISO-8601 UTC Updated timestamp last observed via work_item_get; rejects the update if the work item changed since then.")] DateTimeOffset? lastKnownUpdatedAtUtc = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new UpdateWorkItemContextCommand(workItemId, contextSummary, lastKnownUpdatedAtUtc), cancellationToken);
        return result.ToMarkdownToolResult(_formatter.FormatContextUpdated);
    }

    /// <summary>
    /// Appends a timestamped progress note to a work item activity journal.
    /// </summary>
    /// <param name="workItemId">The work item identifier (e.g. WRK-1, #1, or 1).</param>
    /// <param name="content">The Markdown or plain-text note content.</param>
    /// <param name="author">Optional author name (defaults to <c>"Agent"</c>).</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="CallToolResult"/> containing the compact Markdown confirmation or error details.</returns>
    [McpServerTool(Name = "work_item_add_note"), Description("Appends a timestamped progress note to the work item activity journal.")]
    public async Task<CallToolResult> AddWorkItemNote(
        [Description("Work item identifier (e.g. WRK-1, #1, or 1).")] string workItemId,
        [Description("Markdown or plain-text note content.")] string content,
        [Description("Optional author name (defaults to 'Agent').")] string? author = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new AddWorkItemNoteCommand(workItemId, content, author), cancellationToken);
        return result.ToMarkdownToolResult(_formatter.FormatNoteAdded);
    }

    /// <summary>
    /// Retrieves the chronological activity journal notes for a work item on demand with optional pagination.
    /// </summary>
    /// <param name="workItemId">The work item identifier (e.g. WRK-1, #1, or 1).</param>
    /// <param name="limit">Optional maximum number of most recent notes to return (defaults to 20).</param>
    /// <param name="offset">Optional number of most recent notes to skip for pagination (defaults to 0).</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="CallToolResult"/> containing the compact Markdown notes journal or error details.</returns>
    [McpServerTool(Name = "work_item_list_notes"), Description("Retrieves the chronological activity journal notes for a work item on demand with optional pagination (defaults to the 20 most recent notes).")]
    public async Task<CallToolResult> ListWorkItemNotes(
        [Description("Work item identifier (e.g. WRK-1, #1, or 1).")] string workItemId,
        [Description("Optional maximum number of most recent notes to return (1-100, default 20).")] int? limit = null,
        [Description("Optional number of most recent notes to skip for pagination (default 0).")] int? offset = null,
        CancellationToken cancellationToken = default)
    {
        var effectiveLimit = limit ?? DefaultNotesPageLimit;
        var result = await _mediator.Send(new GetWorkItemNotesQuery(workItemId, effectiveLimit, offset), cancellationToken);
        return result.ToMarkdownToolResult(_formatter.FormatWorkItemNotes);
    }
}
