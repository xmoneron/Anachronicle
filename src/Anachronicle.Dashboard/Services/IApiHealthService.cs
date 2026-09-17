namespace Anachronicle.Dashboard.Services;

public interface IApiHealthService
{
    Task<ApiHealthViewModel> CheckHealthAsync(CancellationToken cancellationToken = default);
}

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
