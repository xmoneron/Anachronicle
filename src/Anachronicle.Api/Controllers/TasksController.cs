using Anachronicle.Api.Application.Tasks.Queries.GetActiveTasks;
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
}
