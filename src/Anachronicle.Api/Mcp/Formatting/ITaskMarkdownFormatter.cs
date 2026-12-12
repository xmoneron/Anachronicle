using Anachronicle.Api.Application.Tasks.Commands.AddTaskNote;
using Anachronicle.Api.Application.Tasks.Commands.AddTodo;
using Anachronicle.Api.Application.Tasks.Commands.UpdateTaskContext;
using Anachronicle.Api.Application.Tasks.Commands.UpdateTaskStatus;
using Anachronicle.Api.Application.Tasks.Commands.UpdateTodo;
using Anachronicle.Api.Application.Tasks.Queries.GetActiveTasksSummary;
using Anachronicle.Api.Application.Tasks.Queries.GetTaskById;
using Anachronicle.Api.Application.Tasks.Queries.GetTaskNotes;

namespace Anachronicle.Api.Mcp.Formatting;

/// <summary>
/// Formats task DTOs and mutation results into compact, token-efficient Markdown payloads for MCP tool responses.
/// </summary>
public interface ITaskMarkdownFormatter
{
    /// <summary>
    /// Formats a list of active task summaries as a compact Markdown overview.
    /// </summary>
    /// <param name="tasks">The active task summaries to format.</param>
    /// <returns>A compact Markdown string listing the active tasks.</returns>
    string FormatActiveList(IReadOnlyList<ActiveTaskSummaryDto> tasks);

    /// <summary>
    /// Formats a detailed task record as a structured Markdown snapshot.
    /// </summary>
    /// <param name="task">The full task detail DTO to format.</param>
    /// <returns>A compact Markdown string containing metadata, context, todos, and task links.</returns>
    string FormatTaskDetail(TaskDetailDto task);

    /// <summary>
    /// Formats a paginated slice of chronological task notes as Markdown.
    /// </summary>
    /// <param name="notes">The paginated task notes DTO.</param>
    /// <returns>A compact Markdown representation of the notes journal.</returns>
    string FormatTaskNotes(TaskNotesDto notes);

    /// <summary>
    /// Formats a todo completion update confirmation as compact Markdown.
    /// </summary>
    /// <param name="result">The todo update result.</param>
    /// <returns>A compact Markdown confirmation message.</returns>
    string FormatTodoUpdated(UpdateTodoResult result);

    /// <summary>
    /// Formats a newly added todo confirmation as compact Markdown.
    /// </summary>
    /// <param name="result">The add todo result.</param>
    /// <returns>A compact Markdown confirmation message.</returns>
    string FormatTodoAdded(AddTodoResult result);

    /// <summary>
    /// Formats a task status transition confirmation as compact Markdown.
    /// </summary>
    /// <param name="result">The status update result.</param>
    /// <returns>A compact Markdown confirmation message.</returns>
    string FormatStatusUpdated(UpdateTaskStatusResult result);

    /// <summary>
    /// Formats a task context summary update confirmation as compact Markdown.
    /// </summary>
    /// <param name="result">The context update result.</param>
    /// <returns>A compact Markdown confirmation message.</returns>
    string FormatContextUpdated(UpdateTaskContextResult result);

    /// <summary>
    /// Formats a newly appended task note confirmation as compact Markdown.
    /// </summary>
    /// <param name="result">The add note result.</param>
    /// <returns>A compact Markdown confirmation message.</returns>
    string FormatNoteAdded(AddTaskNoteResult result);
}
