namespace Anachronicle.Contracts.Health;

/// <summary>
/// Detailed diagnostic response describing the system health and connected subsystems.
/// </summary>
/// <param name="Status">Overall status string (Healthy or Degraded).</param>
/// <param name="Version">Current version of the Anachronicle API.</param>
/// <param name="Server">Name of the server application.</param>
/// <param name="DatabaseHealthy">Indicates whether the database connection test succeeded.</param>
/// <param name="McpTransport">Active Model Context Protocol transport configuration.</param>
/// <param name="TimestampUtc">Timestamp (UTC) when the check was performed.</param>
public sealed record HealthStatusDto(
    string Status,
    string Version,
    string Server,
    bool DatabaseHealthy,
    string McpTransport,
    DateTimeOffset TimestampUtc);
