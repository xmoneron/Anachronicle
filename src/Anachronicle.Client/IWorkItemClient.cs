using Anachronicle.Contracts.WorkItems;

namespace Anachronicle.Client;

/// <summary>
/// Typed HTTP client interface for retrieving work items and their activity journal notes.
/// </summary>
public interface IWorkItemClient
{
    /// <summary>
    /// Retrieves work items and their checklist items.
    /// </summary>
    /// <param name="includeCompleted">When <see langword="true"/>, includes completed work items.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>An <see cref="ApiResult{T}"/> containing the list of work items or error details.</returns>
    Task<ApiResult<IReadOnlyList<WorkItemDto>>> GetActiveWorkItemsAsync(
        bool includeCompleted = false,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves the full read-only detail of a specific work item by identifier.
    /// </summary>
    /// <param name="workItemId">The work item identifier (e.g. WRK-1, #1, or 1).</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>An <see cref="ApiResult{T}"/> containing the work item detail or error/not-found details.</returns>
    Task<ApiResult<WorkItemDetailDto>> GetWorkItemByIdAsync(
        string workItemId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves paginated chronological activity journal notes for a specific work item.
    /// </summary>
    /// <param name="workItemId">The work item identifier (e.g. WRK-1, #1, or 1).</param>
    /// <param name="limit">Optional maximum number of most recent notes to return.</param>
    /// <param name="offset">Optional number of most recent notes to skip for pagination.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>An <see cref="ApiResult{T}"/> containing the paginated notes or error/not-found details.</returns>
    Task<ApiResult<WorkItemNotesDto>> GetWorkItemNotesAsync(
        string workItemId,
        int? limit = null,
        int? offset = null,
        CancellationToken cancellationToken = default);
}
