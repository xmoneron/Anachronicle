using System.Linq.Expressions;
using Anachronicle.Api.Application.Tasks.Dtos;
using Anachronicle.Api.Application.Tasks.Queries.GetActiveTasks;
using Anachronicle.Api.Domain.Entities;

namespace Anachronicle.Api.Application.Tasks.Queries.GetTaskById;

internal static class TaskDetailProjections
{
    public static readonly Expression<Func<TaskRecord, TaskDetailDto>> ToDetailDto = task => new TaskDetailDto(
        "TSK-" + task.Id,
        task.Title,
        task.Objective,
        task.Type.ToString(),
        task.Status.ToString(),
        task.ContextSummary,
        task.ParentTask == null
            ? null
            : new TaskReferenceDto(
                "TSK-" + task.ParentTask.Id,
                task.ParentTask.Title,
                task.ParentTask.Status.ToString()),
        task.CreatedAtUtc,
        task.UpdatedAtUtc,
        task.CompletedAtUtc,
        task.Todos
            .OrderBy(td => td.OrderIndex)
            .ThenBy(td => td.Id)
            .Select(td => new TodoItemResponseDto(
                td.Id,
                td.OrderIndex,
                td.Description,
                td.IsCompleted,
                td.CreatedAtUtc,
                td.CompletedAtUtc))
            .ToList(),
        task.SubTasks
            .OrderBy(st => st.Id)
            .Select(st => new TaskReferenceDto(
                "TSK-" + st.Id,
                st.Title,
                st.Status.ToString()))
            .ToList(),
        task.Notes.Count);
}
