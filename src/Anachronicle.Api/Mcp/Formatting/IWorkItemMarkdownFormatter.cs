using Anachronicle.Api.Application.WorkItems.Commands.AddTodo;
using Anachronicle.Api.Application.WorkItems.Commands.AddWorkItemNote;
using Anachronicle.Api.Application.WorkItems.Commands.UpdateTodo;
using Anachronicle.Api.Application.WorkItems.Commands.UpdateWorkItemContext;
using Anachronicle.Api.Application.WorkItems.Commands.UpdateWorkItemStatus;
using Anachronicle.Api.Application.WorkItems.Queries.GetActiveWorkItemsSummary;
using Anachronicle.Contracts.WorkItems;

namespace Anachronicle.Api.Mcp.Formatting;

/// <summary>
/// Formats work item DTOs and mutation results into compact, token-efficient Markdown payloads for MCP tool responses.
/// </summary>
public interface IWorkItemMarkdownFormatter
{
    /// <summary>
    /// Formats a list of active work item summaries as a compact Markdown overview.
    /// </summary>
    /// <param name="workItems">The active work item summaries to format.</param>
    /// <returns>A compact Markdown string listing the active work items.</returns>
    string FormatActiveList(IReadOnlyList<ActiveWorkItemSummaryDto> workItems);

    /// <summary>
    /// Formats a detailed work item record as a structured Markdown snapshot.
    /// </summary>
    /// <param name="workItem">The full work item detail DTO to format.</param>
    /// <returns>A compact Markdown string containing metadata, context, todos, and work item links.</returns>
    string FormatWorkItemDetail(WorkItemDetailDto workItem);

    /// <summary>
    /// Formats a paginated slice of chronological work item notes as Markdown.
    /// </summary>
    /// <param name="notes">The paginated work item notes DTO.</param>
    /// <returns>A compact Markdown representation of the notes journal.</returns>
    string FormatWorkItemNotes(WorkItemNotesDto notes);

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
    /// Formats a work item status transition confirmation as compact Markdown.
    /// </summary>
    /// <param name="result">The status update result.</param>
    /// <returns>A compact Markdown confirmation message.</returns>
    string FormatStatusUpdated(UpdateWorkItemStatusResult result);

    /// <summary>
    /// Formats a work item context summary update confirmation as compact Markdown.
    /// </summary>
    /// <param name="result">The context update result.</param>
    /// <returns>A compact Markdown confirmation message.</returns>
    string FormatContextUpdated(UpdateWorkItemContextResult result);

    /// <summary>
    /// Formats a newly appended work item note confirmation as compact Markdown.
    /// </summary>
    /// <param name="result">The add note result.</param>
    /// <returns>A compact Markdown confirmation message.</returns>
    string FormatNoteAdded(AddWorkItemNoteResult result);
}
