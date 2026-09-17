namespace Anachronicle.Api.Mcp.Tools;

using System.ComponentModel;
using ModelContextProtocol.Server;

[McpServerToolType]
public class DiagnosticTools
{
    [McpServerTool, Description("Health check and diagnostics for Anachronicle MCP server")]
    public PingResult Ping()
    {
        return new PingResult(
            Status: "ok",
            Server: "Anachronicle",
            Version: "0.1.0",
            TimestampUtc: DateTimeOffset.UtcNow
        );
    }
}

public record PingResult(string Status, string Server, string Version, DateTimeOffset TimestampUtc);
