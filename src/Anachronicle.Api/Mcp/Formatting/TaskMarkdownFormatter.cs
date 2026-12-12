using System.Globalization;
using System.Text;
using Anachronicle.Api.Application.Tasks.Queries.GetActiveTasksSummary;
using Anachronicle.Api.Application.Tasks.Queries.GetTaskById;

namespace Anachronicle.Api.Mcp.Formatting;

/// <summary>
/// Formats task DTOs into compact, token-efficient Markdown payloads for MCP tool responses.
/// </summary>
public static class TaskMarkdownFormatter
{
    /// <summary>
    /// Formats a list of active task summaries as a compact Markdown overview.
    /// </summary>
    /// <param name="tasks">The active task summaries to format.</param>
    /// <returns>A compact Markdown string listing the active tasks.</returns>
    public static string FormatActiveList(IReadOnlyList<ActiveTaskSummaryDto> tasks)
    {
        if (tasks.Count == 0)
        {
            return "No active tasks.";
        }

        var sb = new StringBuilder();
        sb.AppendLine($"# Active Tasks ({tasks.Count})");

        foreach (var task in tasks)
        {
            var parentPart = string.IsNullOrWhiteSpace(task.ParentTaskId)
                ? string.Empty
                : $", parent: {task.ParentTaskId}";

            var updated = task.UpdatedAtUtc.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm'Z'", CultureInfo.InvariantCulture);

            sb.AppendLine($"- **{task.TaskId}** [{task.Status} | {task.Type}] {task.Title} ({task.CompletedTodosCount}/{task.TotalTodosCount} todos{parentPart}, updated: {updated})");
        }

        return sb.ToString().TrimEnd();
    }

    /// <summary>
    /// Formats a detailed task record as a structured Markdown snapshot.
    /// </summary>
    /// <param name="task">The full task detail DTO to format.</param>
    /// <returns>A compact Markdown string containing metadata, context, todos, and task links.</returns>
    public static string FormatTaskDetail(TaskDetailDto task)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"# {task.TaskId}: {task.Title}");
        sb.AppendLine($"- **Status**: {task.Status} | **Type**: {task.Type}");

        var created = task.CreatedAtUtc.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm'Z'", CultureInfo.InvariantCulture);
        var updated = task.UpdatedAtUtc.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm'Z'", CultureInfo.InvariantCulture);
        var completedPart = task.CompletedAtUtc.HasValue
            ? $" | **Completed**: {task.CompletedAtUtc.Value.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm'Z'", CultureInfo.InvariantCulture)}"
            : string.Empty;

        sb.AppendLine($"- **Created**: {created} | **Updated**: {updated}{completedPart}");

        if (task.ParentTask is not null)
        {
            sb.AppendLine($"- **Parent**: {task.ParentTask.TaskId} [{task.ParentTask.Status}] {task.ParentTask.Title}");
        }

        sb.AppendLine();
        sb.AppendLine("## Objective");
        sb.AppendLine(task.Objective);

        if (!string.IsNullOrWhiteSpace(task.ContextSummary))
        {
            sb.AppendLine();
            sb.AppendLine("## Context");
            sb.AppendLine(task.ContextSummary);
        }

        sb.AppendLine();
        var completedTodos = task.Todos.Count(t => t.IsCompleted);
        sb.AppendLine($"## Todos ({completedTodos}/{task.Todos.Count})");
        if (task.Todos.Count == 0)
        {
            sb.AppendLine("_None_");
        }
        else
        {
            foreach (var todo in task.Todos)
            {
                var checkbox = todo.IsCompleted ? "x" : " ";
                sb.AppendLine($"- [{checkbox}] {todo.Description}");
            }
        }

        if (task.SubTasks.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine($"## Sub-tasks ({task.SubTasks.Count})");
            foreach (var subTask in task.SubTasks)
            {
                sb.AppendLine($"- **{subTask.TaskId}** [{subTask.Status}] {subTask.Title}");
            }
        }

        return sb.ToString().TrimEnd();
    }
}
