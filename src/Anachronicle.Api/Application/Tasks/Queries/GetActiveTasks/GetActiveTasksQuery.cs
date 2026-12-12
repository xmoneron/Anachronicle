using Anachronicle.Api.Common.Results;
using Mediator;

namespace Anachronicle.Api.Application.Tasks.Queries.GetActiveTasks;

/// <summary>
/// Query retrieving all active tasks with their associated checklist items.
/// </summary>
public record GetActiveTasksQuery : IQuery<Result<IReadOnlyList<TaskResponseDto>>>;
