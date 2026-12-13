using Anachronicle.Api.Infrastructure.Logging;
using Anachronicle.Api.Infrastructure.Persistence;
using Anachronicle.Contracts.Health;
using Microsoft.AspNetCore.Mvc;

namespace Anachronicle.Api.Controllers;

/// <summary>
/// REST controller providing API health, connectivity, and diagnostic status checks.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
public class HealthController : ControllerBase
{
    private readonly AnachronicleDbContext _dbContext;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<HealthController> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="HealthController"/> class.
    /// </summary>
    /// <param name="dbContext">The database context used for connectivity verification.</param>
    /// <param name="timeProvider">The clock provider used for UTC timestamps.</param>
    /// <param name="logger">The logger instance.</param>
    public HealthController(
        AnachronicleDbContext dbContext,
        TimeProvider timeProvider,
        ILogger<HealthController> logger)
    {
        _dbContext = dbContext;
        _timeProvider = timeProvider;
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
    [ProducesResponseType(typeof(HealthStatusDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStatus()
    {
        bool databaseHealthy = false;
        try
        {
            databaseHealthy = await _dbContext.Database.CanConnectAsync();
        }
        catch (Exception ex)
        {
            _logger.DatabaseHealthCheckFailed(ex);
        }

        var status = new HealthStatusDto(
            Status: databaseHealthy ? "Healthy" : "Degraded",
            Version: "0.1.0",
            Server: "Anachronicle",
            DatabaseHealthy: databaseHealthy,
            McpTransport: "Streamable HTTP (/mcp)",
            TimestampUtc: _timeProvider.GetUtcNow()
        );

        return Ok(status);
    }
}
