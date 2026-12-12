using System.Globalization;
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
public sealed class TaskMarkdownFormatter : ITaskMarkdownFormatter
{
    /// <inheritdoc />
    public string FormatActiveList(IReadOnlyList<ActiveTaskSummaryDto> tasks)
    {
        if (tasks.Count == 0)
        {
            return "No active tasks.";
        }

        return new MarkdownBuilder()
            .Heading(1, $"Active Tasks ({tasks.Count})")
            .Bullets(tasks, FormatActiveSummaryLine)
            .Build();
    }

    /// <inheritdoc />
    public string FormatTaskDetail(TaskDetailDto task)
    {
        var builder = new MarkdownBuilder(256 + (task.ContextSummary?.Length ?? 0))
            .Heading(1, $"{task.TaskId}: {task.Title}");

        AppendMetadata(builder, task);

        builder
            .Section("Objective")
            .Line(task.Objective);

        if (!string.IsNullOrWhiteSpace(task.ContextSummary))
        {
            builder
                .Section("Context")
                .Line(task.ContextSummary);
        }

        AppendTodos(builder, task);
        AppendSubTasks(builder, task);

        return builder.Build();
    }

    /// <inheritdoc />
    public string FormatTaskNotes(TaskNotesDto notes)
    {
        if (notes.Notes.Count == 0)
        {
            return notes.TotalCount == 0
                ? $"No notes recorded for {notes.TaskId}."
                : $"No notes in this page for {notes.TaskId} (total: {notes.TotalCount}).";
        }

        var builder = new MarkdownBuilder()
            .Heading(1, $"Notes for {notes.TaskId} (showing {notes.Notes.Count} of {notes.TotalCount})");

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
            $"Updated todo [#{result.TodoId}] on **{result.TaskId}** to **{state}**: {result.Description} (updated: {result.TaskUpdatedAtUtc.UtcDateTime:O}).");
    }

    /// <inheritdoc />
    public string FormatTodoAdded(AddTodoResult result) =>
        string.Create(
            CultureInfo.InvariantCulture,
            $"Added todo [#{result.TodoId}] to **{result.TaskId}** (order: {result.OrderIndex}): {result.Description} (updated: {result.TaskUpdatedAtUtc.UtcDateTime:O}).");

    /// <inheritdoc />
    public string FormatStatusUpdated(UpdateTaskStatusResult result)
    {
        var completedPart = result.CompletedAtUtc.HasValue
            ? string.Create(CultureInfo.InvariantCulture, $", completed: {result.CompletedAtUtc.Value.UtcDateTime:O}")
            : string.Empty;

        return string.Create(
            CultureInfo.InvariantCulture,
            $"Updated **{result.TaskId}** status: {result.PreviousStatus} -> **{result.Status}** (updated: {result.TaskUpdatedAtUtc.UtcDateTime:O}{completedPart}).");
    }

    /// <inheritdoc />
    public string FormatContextUpdated(UpdateTaskContextResult result) =>
        string.Create(
            CultureInfo.InvariantCulture,
            $"Updated **{result.TaskId}** context ({result.ContextLength} chars; previous: {result.PreviousUpdatedAtUtc.UtcDateTime:O}, updated: {result.TaskUpdatedAtUtc.UtcDateTime:O}).");

    /// <inheritdoc />
    public string FormatNoteAdded(AddTaskNoteResult result) =>
        string.Create(
            CultureInfo.InvariantCulture,
            $"Added note [#{result.NoteId}] to **{result.TaskId}** by {result.Author} (created: {result.CreatedAtUtc.UtcDateTime:O}, updated: {result.TaskUpdatedAtUtc.UtcDateTime:O}).");

    private static string FormatActiveSummaryLine(ActiveTaskSummaryDto task)
    {
        var parentPart = string.IsNullOrWhiteSpace(task.ParentTaskId)
            ? string.Empty
            : $", parent: {task.ParentTaskId}";

        return $"**{task.TaskId}** [{task.Status} | {task.Type}] {task.Title} ({task.CompletedTodosCount}/{task.TotalTodosCount} todos{parentPart}, updated: {FormatIso8601Utc(task.UpdatedAtUtc)})";
    }

    private static void AppendMetadata(MarkdownBuilder builder, TaskDetailDto task)
    {
        var completedPart = task.CompletedAtUtc.HasValue
            ? $" | **Completed**: {FormatIso8601Utc(task.CompletedAtUtc.Value)}"
            : string.Empty;

        builder
            .Bullet($"**Status**: {task.Status} | **Type**: {task.Type}")
            .Bullet($"**Created**: {FormatIso8601Utc(task.CreatedAtUtc)} | **Updated**: {FormatIso8601Utc(task.UpdatedAtUtc)}{completedPart}")
            .Bullet($"**Notes**: {task.NotesCount}");

        if (task.ParentTask is not null)
        {
            builder.Bullet($"**Parent**: {task.ParentTask.TaskId} [{task.ParentTask.Status}] {task.ParentTask.Title}");
        }
    }

    private static void AppendTodos(MarkdownBuilder builder, TaskDetailDto task)
    {
        var completedTodos = task.Todos.Count(t => t.IsCompleted);
        builder.Section($"Todos ({completedTodos}/{task.Todos.Count})");

        if (task.Todos.Count == 0)
        {
            builder.Line("_None_");
            return;
        }

        builder.Checkboxes(task.Todos, t => t.IsCompleted, t => $"{t.Description} [#{t.Id}]");
    }

    private static void AppendSubTasks(MarkdownBuilder builder, TaskDetailDto task)
    {
        if (task.SubTasks.Count == 0)
        {
            return;
        }

        builder
            .Section($"Sub-tasks ({task.SubTasks.Count})")
            .Bullets(task.SubTasks, st => $"**{st.TaskId}** [{st.Status}] {st.Title}");
    }

    private static string FormatIso8601Utc(DateTimeOffset timestamp) =>
        timestamp.UtcDateTime.ToString("O", CultureInfo.InvariantCulture);
}
