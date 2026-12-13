using Anachronicle.Contracts.Health;

namespace Anachronicle.Client;

/// <summary>
/// Typed HTTP client interface for querying Anachronicle API health and infrastructure status.
/// </summary>
public interface IApiHealthClient
{
    /// <summary>
    /// Retrieves the detailed diagnostic status of the backend API and database.
    /// </summary>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>An <see cref="ApiResult{T}"/> containing the health status or connectivity error details.</returns>
    Task<ApiResult<HealthStatusDto>> GetStatusAsync(CancellationToken cancellationToken = default);
}
