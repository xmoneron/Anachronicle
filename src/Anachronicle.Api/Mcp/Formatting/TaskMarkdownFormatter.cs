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
        throw new NotImplementedException();
    }

    /// <summary>
    /// Formats a detailed task record as a structured Markdown snapshot.
    /// </summary>
    /// <param name="task">The full task detail DTO to format.</param>
    /// <returns>A compact Markdown string containing metadata, context, todos, and task links.</returns>
    public static string FormatTaskDetail(TaskDetailDto task)
    {
        throw new NotImplementedException();
    }
}
