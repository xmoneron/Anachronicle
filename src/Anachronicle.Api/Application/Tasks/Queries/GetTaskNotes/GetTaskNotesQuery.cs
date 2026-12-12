using Anachronicle.Api.Common.Results;
using Mediator;

namespace Anachronicle.Api.Application.Tasks.Queries.GetTaskNotes;

/// <summary>
/// Read-only query to retrieve paginated chronological activity journal notes for a task.
/// </summary>
/// <param name="TaskId">The task identifier (e.g. TSK-1, #1, or 1).</param>
/// <param name="Limit">Optional maximum number of most recent notes to return.</param>
/// <param name="Offset">Optional number of most recent notes to skip for pagination.</param>
public record GetTaskNotesQuery(string TaskId, int? Limit = null, int? Offset = null)
    : IQuery<Result<TaskNotesDto>>;
