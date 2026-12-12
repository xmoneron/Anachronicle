using Anachronicle.Api.Application.Tasks.Queries.GetActiveTasks;
using Anachronicle.Api.Domain.Entities;

namespace Anachronicle.Api.Application.Tasks.Mapping;

internal static class TaskResponseMapper
{
    public static TaskResponseDto ToResponseDto(this TaskRecord task) => new(
        TaskId: task.TaskId,
        Title: task.Title,
        Objective: task.Objective,
        Type: task.Type.ToString(),
        Status: task.Status.ToString(),
        ContextSummary: task.ContextSummary,
        ParentTaskId: task.ParentTaskId.HasValue ? $"TSK-{task.ParentTaskId.Value}" : null,
        CreatedAtUtc: task.CreatedAtUtc,
        UpdatedAtUtc: task.UpdatedAtUtc,
        Todos: task.Todos
            .OrderBy(t => t.OrderIndex)
            .ThenBy(t => t.Id)
            .Select(t => new TodoItemResponseDto(
                Id: t.Id,
                OrderIndex: t.OrderIndex,
                Description: t.Description,
                IsCompleted: t.IsCompleted,
                CreatedAtUtc: t.CreatedAtUtc,
                CompletedAtUtc: t.CompletedAtUtc))
            .ToList());
}
