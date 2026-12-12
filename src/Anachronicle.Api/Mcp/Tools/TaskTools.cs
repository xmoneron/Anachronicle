using System.ComponentModel;
using Anachronicle.Api.Application.Tasks.Commands.AddTaskNote;
using Anachronicle.Api.Application.Tasks.Commands.AddTodo;
using Anachronicle.Api.Application.Tasks.Commands.TaskInitialize;
using Anachronicle.Api.Application.Tasks.Commands.UpdateTaskContext;
using Anachronicle.Api.Application.Tasks.Commands.UpdateTaskStatus;
using Anachronicle.Api.Application.Tasks.Commands.UpdateTodo;
using Anachronicle.Api.Application.Tasks.Queries.GetActiveTasksSummary;
using Anachronicle.Api.Application.Tasks.Queries.GetTaskById;
using Anachronicle.Api.Application.Tasks.Queries.GetTaskNotes;
using Anachronicle.Api.Mcp.Extensions;
using Anachronicle.Api.Mcp.Formatting;
using Mediator;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace Anachronicle.Api.Mcp.Tools;

/// <summary>
/// Provides Model Context Protocol (MCP) tools for creating, configuring, and tracking tasks.
/// </summary>
[McpServerToolType]
public class TaskTools
{
    private const int DefaultNotesPageLimit = 20;

    private readonly IMediator _mediator;
    private readonly ITaskMarkdownFormatter _formatter;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskTools"/> class.
    /// </summary>
    /// <param name="mediator">The mediator instance for dispatching CQRS commands and queries.</param>
    /// <param name="formatter">The Markdown formatter for MCP tool responses.</param>
    public TaskTools(IMediator mediator, ITaskMarkdownFormatter formatter)
    {
        _mediator = mediator;
        _formatter = formatter;
    }

    /// <summary>
    /// Initializes a new task with its objective, context, and initial todo checklist.
    /// </summary>
    /// <param name="command">The task initialization command payload.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="CallToolResult"/> containing either the initialized task payload or error details.</returns>
    [McpServerTool(Name = "task_initialize"), Description("Initializes a new task with its objective, context, and initial todo checklist.")]
    public async Task<CallToolResult> InitializeTask(
        [Description("Task initialization payload.")] TaskInitializeCommand command,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.ToCallToolResult(r => r.Message);
    }

    /// <summary>
    /// Lists all non-completed tasks as a compact Markdown summary without full context.
    /// </summary>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="CallToolResult"/> containing the compact Markdown list of active tasks.</returns>
    [McpServerTool(Name = "task_list_active"), Description("Lists all non-completed tasks as a compact Markdown summary without full context.")]
    public async Task<CallToolResult> ListActiveTasks(CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetActiveTasksSummaryQuery(), cancellationToken);
        return result.ToMarkdownToolResult(_formatter.FormatActiveList);
    }

    /// <summary>
    /// Retrieves the full read-only context, metadata, todos, and parent/sub-task links for any task.
    /// </summary>
    /// <param name="taskId">The task identifier (e.g. TSK-1, #1, or 1).</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="CallToolResult"/> containing the compact Markdown snapshot of the task or error details.</returns>
    [McpServerTool(Name = "task_get"), Description("Retrieves the full read-only context, metadata, todos, and parent/sub-task links for any task (e.g. TSK-1 or 1).")]
    public async Task<CallToolResult> GetTask(
        [Description("Task identifier (e.g. TSK-1, #1, or 1).")] string taskId,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetTaskByIdQuery(taskId), cancellationToken);
        return result.ToMarkdownToolResult(_formatter.FormatTaskDetail);
    }

    /// <summary>
    /// Toggles the completion state of a specific todo item belonging to a task.
    /// </summary>
    /// <param name="taskId">The task identifier (e.g. TSK-1, #1, or 1).</param>
    /// <param name="todoId">The todo item identifier shown as [#id] in <c>task_get</c>.</param>
    /// <param name="isCompleted">The target completion state.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="CallToolResult"/> containing the compact Markdown confirmation or error details.</returns>
    [McpServerTool(Name = "task_update_todo"), Description("Toggles completion state of a specific todo item (use [#id] from task_get).")]
    public async Task<CallToolResult> UpdateTodo(
        [Description("Task identifier (e.g. TSK-1, #1, or 1).")] string taskId,
        [Description("Todo item identifier shown as [#id] in task_get.")] int todoId,
        [Description("Target completion state (true = completed, false = pending).")] bool isCompleted,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new UpdateTodoCommand(taskId, todoId, isCompleted), cancellationToken);
        return result.ToMarkdownToolResult(_formatter.FormatTodoUpdated);
    }

    /// <summary>
    /// Appends a new pending todo item to a task checklist.
    /// </summary>
    /// <param name="taskId">The task identifier (e.g. TSK-1, #1, or 1).</param>
    /// <param name="description">The actionable description of the todo item.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="CallToolResult"/> containing the compact Markdown confirmation or error details.</returns>
    [McpServerTool(Name = "task_add_todo"), Description("Appends a new pending todo item to a task checklist.")]
    public async Task<CallToolResult> AddTodo(
        [Description("Task identifier (e.g. TSK-1, #1, or 1).")] string taskId,
        [Description("Actionable description of the todo item.")] string description,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new AddTodoCommand(taskId, description), cancellationToken);
        return result.ToMarkdownToolResult(_formatter.FormatTodoAdded);
    }

    /// <summary>
    /// Transitions a task to a new lifecycle status.
    /// </summary>
    /// <param name="taskId">The task identifier (e.g. TSK-1, #1, or 1).</param>
    /// <param name="status">The target status (Open, InProgress, Paused, Blocked, or Completed).</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="CallToolResult"/> containing the compact Markdown confirmation or error details.</returns>
    [McpServerTool(Name = "task_update_status"), Description("Transitions a task to a new lifecycle status (Open, InProgress, Paused, Blocked, Completed).")]
    public async Task<CallToolResult> UpdateTaskStatus(
        [Description("Task identifier (e.g. TSK-1, #1, or 1).")] string taskId,
        [Description("Target status: Open, InProgress, Paused, Blocked, or Completed.")] string status,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new UpdateTaskStatusCommand(taskId, status), cancellationToken);
        return result.ToMarkdownToolResult(_formatter.FormatStatusUpdated);
    }

    /// <summary>
    /// Updates the living Markdown context summary of a task, with optional optimistic concurrency detection.
    /// </summary>
    /// <param name="taskId">The task identifier (e.g. TSK-1, #1, or 1).</param>
    /// <param name="contextSummary">The new Markdown context summary.</param>
    /// <param name="lastKnownUpdatedAtUtc">
    /// Optional ISO-8601 UTC <c>Updated</c> timestamp last observed via <c>task_get</c>.
    /// If another agent modified the task since this timestamp, the update is rejected with a concurrency conflict instead of overwriting.
    /// </param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="CallToolResult"/> containing the compact Markdown confirmation or error details.</returns>
    [McpServerTool(Name = "task_update_context"), Description("Updates the living Markdown ContextSummary of a task. Pass lastKnownUpdatedAtUtc (the Updated timestamp from your last task_get) to prevent overwriting concurrent updates.")]
    public async Task<CallToolResult> UpdateTaskContext(
        [Description("Task identifier (e.g. TSK-1, #1, or 1).")] string taskId,
        [Description("New Markdown context summary replacing the previous summary.")] string contextSummary,
        [Description("Optional ISO-8601 UTC Updated timestamp last observed via task_get; rejects the update if the task changed since then.")] DateTimeOffset? lastKnownUpdatedAtUtc = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new UpdateTaskContextCommand(taskId, contextSummary, lastKnownUpdatedAtUtc), cancellationToken);
        return result.ToMarkdownToolResult(_formatter.FormatContextUpdated);
    }

    /// <summary>
    /// Appends a timestamped progress note to a task activity journal.
    /// </summary>
    /// <param name="taskId">The task identifier (e.g. TSK-1, #1, or 1).</param>
    /// <param name="content">The Markdown or plain-text note content.</param>
    /// <param name="author">Optional author name (defaults to <c>"Agent"</c>).</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="CallToolResult"/> containing the compact Markdown confirmation or error details.</returns>
    [McpServerTool(Name = "task_add_note"), Description("Appends a timestamped progress note to the task activity journal.")]
    public async Task<CallToolResult> AddTaskNote(
        [Description("Task identifier (e.g. TSK-1, #1, or 1).")] string taskId,
        [Description("Markdown or plain-text note content.")] string content,
        [Description("Optional author name (defaults to 'Agent').")] string? author = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new AddTaskNoteCommand(taskId, content, author), cancellationToken);
        return result.ToMarkdownToolResult(_formatter.FormatNoteAdded);
    }

    /// <summary>
    /// Retrieves the chronological activity journal notes for a task on demand with optional pagination.
    /// </summary>
    /// <param name="taskId">The task identifier (e.g. TSK-1, #1, or 1).</param>
    /// <param name="limit">Optional maximum number of most recent notes to return (defaults to 20).</param>
    /// <param name="offset">Optional number of most recent notes to skip for pagination (defaults to 0).</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="CallToolResult"/> containing the compact Markdown notes journal or error details.</returns>
    [McpServerTool(Name = "task_list_notes"), Description("Retrieves the chronological activity journal notes for a task on demand with optional pagination (defaults to the 20 most recent notes).")]
    public async Task<CallToolResult> ListTaskNotes(
        [Description("Task identifier (e.g. TSK-1, #1, or 1).")] string taskId,
        [Description("Optional maximum number of most recent notes to return (1-100, default 20).")] int? limit = null,
        [Description("Optional number of most recent notes to skip for pagination (default 0).")] int? offset = null,
        CancellationToken cancellationToken = default)
    {
        var effectiveLimit = limit ?? DefaultNotesPageLimit;
        var result = await _mediator.Send(new GetTaskNotesQuery(taskId, effectiveLimit, offset), cancellationToken);
        return result.ToMarkdownToolResult(_formatter.FormatTaskNotes);
    }
}
