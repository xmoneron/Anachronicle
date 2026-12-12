using Anachronicle.Api.Common.Results;
using Mediator;

namespace Anachronicle.Api.Application.Tasks.Queries.GetTaskById;

/// <summary>
/// Query to retrieve the full read-only context and relationships of a task by its identifier.
/// </summary>
/// <param name="TaskId">The task identifier (e.g. TSK-1, #1, or 1).</param>
public record GetTaskByIdQuery(string TaskId) : IQuery<Result<TaskDetailDto>>;
