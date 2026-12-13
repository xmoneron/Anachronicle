using Anachronicle.Api.Application.WorkItems.Queries.GetActiveWorkItems;
using Anachronicle.Api.Application.WorkItems.Queries.GetWorkItemById;
using Anachronicle.Api.Application.WorkItems.Queries.GetWorkItemNotes;
using Anachronicle.Api.Controllers.Extensions;
using Anachronicle.Contracts.WorkItems;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Anachronicle.Api.Controllers;

/// <summary>
/// REST controller providing endpoints for managing and retrieving work items.
/// </summary>
[ApiController]
[Route("api/work-items")]
public class WorkItemsController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="WorkItemsController"/> class.
    /// </summary>
    /// <param name="mediator">The mediator instance for dispatching queries and commands.</param>
    public WorkItemsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Retrieves work items with their associated checklist items (active only by default, or all when <paramref name="includeCompleted"/> is <see langword="true"/>).
    /// </summary>
    /// <param name="includeCompleted">When <see langword="true"/>, includes completed work items in the response.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>An HTTP 200 result containing the list of work items.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<WorkItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActiveWorkItems(
        [FromQuery] bool includeCompleted = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetActiveWorkItemsQuery(includeCompleted), cancellationToken);
        return result.ToActionResult(this);
    }

    /// <summary>
    /// Retrieves the full read-only details, context, checklist items, and relationships of a specific work item.
    /// </summary>
    /// <param name="workItemId">The work item identifier (e.g. WRK-1, #1, or 1).</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>An HTTP 200 result containing the work item details, or 400/404 problem details on failure.</returns>
    [HttpGet("{workItemId}")]
    [ProducesResponseType(typeof(WorkItemDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetWorkItemById(string workItemId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetWorkItemByIdQuery(workItemId), cancellationToken);
        return result.ToActionResult(this);
    }

    /// <summary>
    /// Retrieves the paginated chronological activity journal notes for a specific work item.
    /// </summary>
    /// <param name="workItemId">The work item identifier (e.g. WRK-1, #1, or 1).</param>
    /// <param name="limit">Optional maximum number of most recent notes to return.</param>
    /// <param name="offset">Optional number of most recent notes to skip for pagination.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>An HTTP 200 result containing the paginated notes, or 400/404 problem details on failure.</returns>
    [HttpGet("{workItemId}/notes")]
    [ProducesResponseType(typeof(WorkItemNotesDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetWorkItemNotes(
        string workItemId,
        [FromQuery] int? limit = null,
        [FromQuery] int? offset = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetWorkItemNotesQuery(workItemId, limit, offset), cancellationToken);
        return result.ToActionResult(this);
    }
}
