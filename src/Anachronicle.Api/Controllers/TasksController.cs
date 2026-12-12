using Anachronicle.Api.Application.Tasks.Queries.GetActiveTasks;
using Anachronicle.Api.Application.Tasks.Queries.GetTaskById;
using Anachronicle.Api.Application.Tasks.Queries.GetTaskNotes;
using Anachronicle.Api.Controllers.Extensions;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Anachronicle.Api.Controllers;

/// <summary>
/// REST controller providing endpoints for managing and retrieving tasks.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="TasksController"/> class.
    /// </summary>
    /// <param name="mediator">The mediator instance for dispatching queries and commands.</param>
    public TasksController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Retrieves tasks with their associated checklist items (active only by default, or all when <paramref name="includeCompleted"/> is <see langword="true"/>).
    /// </summary>
    /// <param name="includeCompleted">When <see langword="true"/>, includes completed tasks in the response.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>An HTTP 200 result containing the list of tasks.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TaskResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActiveTasks(
        [FromQuery] bool includeCompleted = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetActiveTasksQuery(includeCompleted), cancellationToken);
        return result.ToActionResult(this);
    }

    /// <summary>
    /// Retrieves the full read-only details, context, checklist items, and relationships of a specific task.
    /// </summary>
    /// <param name="taskId">The task identifier (e.g. TSK-1, #1, or 1).</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>An HTTP 200 result containing the task details, or 400/404 problem details on failure.</returns>
    [HttpGet("{taskId}")]
    [ProducesResponseType(typeof(TaskDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTaskById(string taskId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetTaskByIdQuery(taskId), cancellationToken);
        return result.ToActionResult(this);
    }

    /// <summary>
    /// Retrieves the paginated chronological activity journal notes for a specific task.
    /// </summary>
    /// <param name="taskId">The task identifier (e.g. TSK-1, #1, or 1).</param>
    /// <param name="limit">Optional maximum number of most recent notes to return.</param>
    /// <param name="offset">Optional number of most recent notes to skip for pagination.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>An HTTP 200 result containing the paginated notes, or 400/404 problem details on failure.</returns>
    [HttpGet("{taskId}/notes")]
    [ProducesResponseType(typeof(TaskNotesDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTaskNotes(
        string taskId,
        [FromQuery] int? limit = null,
        [FromQuery] int? offset = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetTaskNotesQuery(taskId, limit, offset), cancellationToken);
        return result.ToActionResult(this);
    }
}
