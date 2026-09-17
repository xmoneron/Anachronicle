namespace Anachronicle.Dashboard.Services;

using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;

public class ApiHealthService : IApiHealthService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ApiHealthService> _logger;

    public ApiHealthService(HttpClient httpClient, ILogger<ApiHealthService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<ApiHealthViewModel> CheckHealthAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<ApiStatusDto>("api/v1/health/status", cancellationToken);
            if (response != null)
            {
                return new ApiHealthViewModel(
                    IsConnected: true,
                    Status: response.Status,
                    Version: response.Version,
                    Server: response.Server,
                    DatabaseHealthy: response.DatabaseHealthy,
                    McpTransport: response.McpTransport,
                    TimestampUtc: response.TimestampUtc,
                    ErrorMessage: null
                );
            }

            return new ApiHealthViewModel(false, "Unknown", "N/A", "N/A", false, "N/A", null, "Empty response received");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to connect to Anachronicle API");
            return new ApiHealthViewModel(false, "Unreachable", "N/A", "N/A", false, "N/A", null, ex.Message);
        }
    }

    private sealed record ApiStatusDto(
        [property: JsonPropertyName("status")] string Status,
        [property: JsonPropertyName("version")] string Version,
        [property: JsonPropertyName("server")] string Server,
        [property: JsonPropertyName("databaseHealthy")] bool DatabaseHealthy,
        [property: JsonPropertyName("mcpTransport")] string McpTransport,
        [property: JsonPropertyName("timestampUtc")] DateTimeOffset TimestampUtc
    );
}
