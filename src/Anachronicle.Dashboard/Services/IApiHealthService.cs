namespace Anachronicle.Dashboard.Services;

/// <summary>
/// Service interface for querying API health and infrastructure status for the dashboard.
/// </summary>
public interface IApiHealthService
{
    /// <summary>
    /// Checks the health and connectivity of the backend Anachronicle API.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>A view model representing the current API connectivity and diagnostic status.</returns>
    Task<ApiHealthViewModel> CheckHealthAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// View model representing the API connectivity and system health displayed on the dashboard.
/// </summary>
/// <param name="IsConnected">Whether the HTTP connection to the API succeeded.</param>
/// <param name="Status">Overall health status string.</param>
/// <param name="Version">API version string.</param>
/// <param name="Server">Server name identifier.</param>
/// <param name="DatabaseHealthy">Whether the backend PostgreSQL database is reported as healthy.</param>
/// <param name="McpTransport">Transport type configured for the MCP server.</param>
/// <param name="TimestampUtc">Timestamp (UTC) of the health response.</param>
/// <param name="ErrorMessage">Error message if connectivity failed.</param>
public record ApiHealthViewModel(
    bool IsConnected,
    string Status,
    string Version,
    string Server,
    bool DatabaseHealthy,
    string McpTransport,
    DateTimeOffset? TimestampUtc,
    string? ErrorMessage
);
