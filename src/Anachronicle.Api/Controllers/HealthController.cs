namespace Anachronicle.Api.Controllers;

using Anachronicle.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

[ApiController]
[Route("api/v1/[controller]")]
public class HealthController : ControllerBase
{
    private readonly AnachronicleDbContext _dbContext;
    private readonly ILogger<HealthController> _logger;

    public HealthController(AnachronicleDbContext dbContext, ILogger<HealthController> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetHealth()
    {
        return Ok(new { status = "Healthy" });
    }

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

public record HealthStatusResponse(
    string Status,
    string Version,
    string Server,
    bool DatabaseHealthy,
    string McpTransport,
    DateTimeOffset TimestampUtc
);
