using Anachronicle.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Anachronicle.Api.Controllers;

/// <summary>
/// REST controller providing API health, connectivity, and diagnostic status checks.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
public class HealthController : ControllerBase
{
    private readonly AnachronicleDbContext _dbContext;
    private readonly ILogger<HealthController> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="HealthController"/> class.
    /// </summary>
    /// <param name="dbContext">The database context used for connectivity verification.</param>
    /// <param name="logger">The logger instance.</param>
    public HealthController(AnachronicleDbContext dbContext, ILogger<HealthController> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Returns a simple health status check for readiness and liveness probes.
    /// </summary>
    /// <returns>An HTTP 200 result indicating basic operational health.</returns>
    [HttpGet]
    public IActionResult GetHealth()
    {
        return Ok(new { status = "Healthy" });
    }

    /// <summary>
    /// Returns a detailed diagnostic status of the server, database connectivity, and MCP transport.
    /// </summary>
    /// <returns>An HTTP 200 result containing detailed health and infrastructure status.</returns>
    [HttpGet("status")]
    public async Task<IActionResult> GetStatus()
    {
        bool databaseHealthy = false;
        try
        {
            databaseHealthy = await _dbContext.Database.CanConnectAsync();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to connect to SQLite database during health check");
        }

        var status = new HealthStatusResponse(
            Status: databaseHealthy ? "Healthy" : "Degraded",
            Version: "0.1.0",
            Server: "Anachronicle",
            DatabaseHealthy: databaseHealthy,
            McpTransport: "Streamable HTTP (/mcp)",
            TimestampUtc: DateTimeOffset.UtcNow
        );

        return Ok(status);
    }
}

/// <summary>
/// Detailed diagnostic response describing the system health and connected subsystems.
/// </summary>
/// <param name="Status">Overall status string (Healthy or Degraded).</param>
/// <param name="Version">Current version of the Anachronicle API.</param>
/// <param name="Server">Name of the server application.</param>
/// <param name="DatabaseHealthy">Indicates whether the database connection test succeeded.</param>
/// <param name="McpTransport">Active Model Context Protocol transport configuration.</param>
/// <param name="TimestampUtc">Timestamp (UTC) when the check was performed.</param>
public record HealthStatusResponse(
    string Status,
    string Version,
    string Server,
    bool DatabaseHealthy,
    string McpTransport,
    DateTimeOffset TimestampUtc
);
