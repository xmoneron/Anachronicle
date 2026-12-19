using Anachronicle.Contracts.Health;
using Microsoft.Extensions.Logging;

namespace Anachronicle.Client;

/// <summary>
/// Typed HTTP client implementation for querying Anachronicle API health and diagnostic status.
/// </summary>
public sealed class ApiHealthClient : IApiHealthClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ApiHealthClient> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ApiHealthClient"/> class.
    /// </summary>
    /// <param name="httpClient">The configured HTTP client for communicating with the Anachronicle API.</param>
    /// <param name="logger">The logger instance.</param>
    public ApiHealthClient(HttpClient httpClient, ILogger<ApiHealthClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    /// <inheritdoc />
    public Task<ApiResult<HealthStatusDto>> GetStatusAsync(CancellationToken cancellationToken = default) =>
        _httpClient.GetApiResultAsync<HealthStatusDto>(
            "api/v1/health/status",
            emptyPayloadMessage: "API returned an empty health status payload.",
            onFailure: ex => _logger.ApiConnectionFailed(ex),
            cancellationToken: cancellationToken);
}
