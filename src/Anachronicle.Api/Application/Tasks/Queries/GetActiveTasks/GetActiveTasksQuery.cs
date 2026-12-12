using Anachronicle.Api.Common.Results;
using Mediator;

namespace Anachronicle.Api.Application.Tasks.Queries.GetActiveTasks;

/// <summary>
/// Query retrieving tasks with their associated checklist items, optionally including completed tasks.
/// </summary>
/// <param name="IncludeCompleted">When <see langword="true"/>, includes tasks with <c>Completed</c> status.</param>
public record GetActiveTasksQuery(bool IncludeCompleted = false) : IQuery<Result<IReadOnlyList<TaskResponseDto>>>;
