using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Anachronicle.Api.Mcp.Tools;

/// <summary>
/// Provides diagnostic and health check MCP tools for verifying server connectivity.
/// </summary>
[McpServerToolType]
public class DiagnosticTools
{
    private readonly TimeProvider _timeProvider;

    /// <summary>
    /// Initializes a new instance of the <see cref="DiagnosticTools"/> class.
    /// </summary>
    /// <param name="timeProvider">The clock provider used for UTC timestamps.</param>
    public DiagnosticTools(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
    }

    /// <summary>
    /// Executes a ping request to verify that the MCP server is responsive.
    /// </summary>
    /// <returns>A <see cref="PingResult"/> with the server status, name, version, and timestamp.</returns>
    [McpServerTool, Description("Health check and diagnostics for Anachronicle MCP server")]
    public PingResult Ping()
    {
        return new PingResult(
            Status: "ok",
            Server: "Anachronicle",
            Version: "0.1.0",
            TimestampUtc: _timeProvider.GetUtcNow()
        );
    }
}

/// <summary>
/// Result payload returned by the diagnostic ping MCP tool.
/// </summary>
/// <param name="Status">The operational status of the MCP server.</param>
/// <param name="Server">The server identifier name.</param>
/// <param name="Version">The current server version.</param>
/// <param name="TimestampUtc">The timestamp (UTC) of the ping response.</param>
public record PingResult(string Status, string Server, string Version, DateTimeOffset TimestampUtc);
