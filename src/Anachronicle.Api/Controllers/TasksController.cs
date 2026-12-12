using Anachronicle.Api.Application.Tasks.Queries.GetActiveTasks;
using Anachronicle.Api.Application.Tasks.Queries.GetTaskById;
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
    /// Retrieves all currently active tasks with their associated checklist items.
    /// </summary>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>An HTTP 200 result containing the list of active tasks.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TaskResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActiveTasks(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetActiveTasksQuery(), cancellationToken);

        if (result.IsFailure)
        {
            return Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: result.Error.Code,
                detail: result.Error.Message);
        }

        return Ok(result.Value);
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
    public Task<IActionResult> GetTaskById(string taskId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
