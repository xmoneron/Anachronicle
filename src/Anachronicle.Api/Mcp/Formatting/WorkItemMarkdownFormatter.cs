using System.Globalization;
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
public sealed class WorkItemMarkdownFormatter : IWorkItemMarkdownFormatter
{
    /// <inheritdoc />
    public string FormatActiveList(IReadOnlyList<ActiveWorkItemSummaryDto> workItems)
    {
        if (workItems.Count == 0)
        {
            return "No active work items.";
        }

        return new MarkdownBuilder()
            .Heading(1, $"Active Work Items ({workItems.Count})")
            .Bullets(workItems, FormatActiveSummaryLine)
            .Build();
    }

    /// <inheritdoc />
    public string FormatWorkItemDetail(WorkItemDetailDto workItem)
    {
        var builder = new MarkdownBuilder(256 + (workItem.ContextSummary?.Length ?? 0))
            .Heading(1, $"{workItem.WorkItemId}: {workItem.Title}");

        AppendMetadata(builder, workItem);

        builder
            .Section("Objective")
            .Line(workItem.Objective);

        if (!string.IsNullOrWhiteSpace(workItem.ContextSummary))
        {
            builder
                .Section("Context")
                .Line(workItem.ContextSummary);
        }

        AppendTodos(builder, workItem);
        AppendSubWorkItems(builder, workItem);

        return builder.Build();
    }

    /// <inheritdoc />
    public string FormatWorkItemNotes(WorkItemNotesDto notes)
    {
        if (notes.Notes.Count == 0)
        {
            return notes.TotalCount == 0
                ? $"No notes recorded for {notes.WorkItemId}."
                : $"No notes in this page for {notes.WorkItemId} (total: {notes.TotalCount}).";
        }

        var builder = new MarkdownBuilder()
            .Heading(1, $"Notes for {notes.WorkItemId} (showing {notes.Notes.Count} of {notes.TotalCount})");

        foreach (var note in notes.Notes)
        {
            builder
                .Section($"[#{note.Id}] {FormatIso8601Utc(note.CreatedAtUtc)} — {note.Author}")
                .Line(note.Content);
        }

        if (notes.HasMore)
        {
            builder
                .BlankLine()
                .Line("_More older notes available (increase offset to paginate)._");
        }

        return builder.Build();
    }

    /// <inheritdoc />
    public string FormatTodoUpdated(UpdateTodoResult result)
    {
        var state = result.IsCompleted ? "completed" : "pending";
        return string.Create(
            CultureInfo.InvariantCulture,
            $"Updated todo [#{result.TodoId}] on **{result.WorkItemId}** to **{state}**: {result.Description} (updated: {result.WorkItemUpdatedAtUtc.UtcDateTime:O}).");
    }

    /// <inheritdoc />
    public string FormatTodoAdded(AddTodoResult result) =>
        string.Create(
            CultureInfo.InvariantCulture,
            $"Added todo [#{result.TodoId}] to **{result.WorkItemId}**: {result.Description} (updated: {result.WorkItemUpdatedAtUtc.UtcDateTime:O}).");

    /// <inheritdoc />
    public string FormatStatusUpdated(UpdateWorkItemStatusResult result)
    {
        var completedPart = result.CompletedAtUtc.HasValue
            ? string.Create(CultureInfo.InvariantCulture, $", completed: {result.CompletedAtUtc.Value.UtcDateTime:O}")
            : string.Empty;

        return string.Create(
            CultureInfo.InvariantCulture,
            $"Updated **{result.WorkItemId}** status: {result.PreviousStatus} -> **{result.Status}** (updated: {result.WorkItemUpdatedAtUtc.UtcDateTime:O}{completedPart}).");
    }

    /// <inheritdoc />
    public string FormatContextUpdated(UpdateWorkItemContextResult result) =>
        string.Create(
            CultureInfo.InvariantCulture,
            $"Updated **{result.WorkItemId}** context ({result.ContextLength} chars; previous: {result.PreviousUpdatedAtUtc.UtcDateTime:O}, updated: {result.WorkItemUpdatedAtUtc.UtcDateTime:O}).");

    /// <inheritdoc />
    public string FormatNoteAdded(AddWorkItemNoteResult result) =>
        string.Create(
            CultureInfo.InvariantCulture,
            $"Added note [#{result.NoteId}] to **{result.WorkItemId}** by {result.Author} (created: {result.CreatedAtUtc.UtcDateTime:O}, updated: {result.WorkItemUpdatedAtUtc.UtcDateTime:O}).");

    private static string FormatActiveSummaryLine(ActiveWorkItemSummaryDto workItem)
    {
        var parentPart = string.IsNullOrWhiteSpace(workItem.ParentWorkItemId)
            ? string.Empty
            : $", parent: {workItem.ParentWorkItemId}";

        return $"**{workItem.WorkItemId}** [{workItem.Status} | {workItem.Type}] {workItem.Title} ({workItem.CompletedTodosCount}/{workItem.TotalTodosCount} todos{parentPart}, updated: {FormatIso8601Utc(workItem.UpdatedAtUtc)})";
    }

    private static void AppendMetadata(MarkdownBuilder builder, WorkItemDetailDto workItem)
    {
        var completedPart = workItem.CompletedAtUtc.HasValue
            ? $" | **Completed**: {FormatIso8601Utc(workItem.CompletedAtUtc.Value)}"
            : string.Empty;

        builder
            .Bullet($"**Status**: {workItem.Status} | **Type**: {workItem.Type}")
            .Bullet($"**Created**: {FormatIso8601Utc(workItem.CreatedAtUtc)} | **Updated**: {FormatIso8601Utc(workItem.UpdatedAtUtc)}{completedPart}")
            .Bullet($"**Notes**: {workItem.NotesCount}");

        if (workItem.ParentWorkItem is not null)
        {
            builder.Bullet($"**Parent**: {workItem.ParentWorkItem.WorkItemId} [{workItem.ParentWorkItem.Status}] {workItem.ParentWorkItem.Title}");
        }
    }

    private static void AppendTodos(MarkdownBuilder builder, WorkItemDetailDto workItem)
    {
        var completedTodos = workItem.Todos.Count(t => t.IsCompleted);
        builder.Section($"Todos ({completedTodos}/{workItem.Todos.Count})");

        if (workItem.Todos.Count == 0)
        {
            builder.Line("_None_");
            return;
        }

        builder.Checkboxes(workItem.Todos, t => t.IsCompleted, t => $"{t.Description} [#{t.Id}]");
    }

    private static void AppendSubWorkItems(MarkdownBuilder builder, WorkItemDetailDto workItem)
    {
        if (workItem.SubWorkItems.Count == 0)
        {
            return;
        }

        builder
            .Section($"Sub-items ({workItem.SubWorkItems.Count})")
            .Bullets(workItem.SubWorkItems, st => $"**{st.WorkItemId}** [{st.Status}] {st.Title}");
    }

    private static string FormatIso8601Utc(DateTimeOffset timestamp) =>
        timestamp.UtcDateTime.ToString("O", CultureInfo.InvariantCulture);
}
