using Anachronicle.Contracts.WorkItems;
using Microsoft.Extensions.Logging;

namespace Anachronicle.Client;

/// <summary>
/// Typed HTTP client implementation for retrieving work items and activity journal notes from the Anachronicle API.
/// </summary>
public sealed class WorkItemClient : IWorkItemClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<WorkItemClient> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="WorkItemClient"/> class.
    /// </summary>
    /// <param name="httpClient">The configured HTTP client for communicating with the Anachronicle API.</param>
    /// <param name="logger">The logger instance.</param>
    public WorkItemClient(HttpClient httpClient, ILogger<WorkItemClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<ApiResult<IReadOnlyList<WorkItemDto>>> GetActiveWorkItemsAsync(
        bool includeCompleted = false,
        CancellationToken cancellationToken = default)
    {
        var url = includeCompleted ? "api/work-items?includeCompleted=true" : "api/work-items";
        var result = await _httpClient.GetApiResultAsync<IReadOnlyList<WorkItemDto>>(
            url,
            emptyPayloadMessage: "API returned an empty work items payload.",
            onFailure: ex => _logger.WorkItemsFetchFailed(ex),
            cancellationToken: cancellationToken);

        if (result.IsSuccess && result.Value is not null)
        {
            _logger.WorkItemsFetchSucceeded(result.Value.Count);
        }

        return result;
    }

    /// <inheritdoc />
    public async Task<ApiResult<WorkItemDetailDto>> GetWorkItemByIdAsync(
        string workItemId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(workItemId))
        {
            return ApiResult<WorkItemDetailDto>.Failure("Work item identifier is required.");
        }

        var trimmedId = workItemId.Trim();
        var result = await _httpClient.GetApiResultAsync<WorkItemDetailDto>(
            $"api/work-items/{Uri.EscapeDataString(trimmedId)}",
            emptyPayloadMessage: "API returned an empty work item detail payload.",
            onFailure: ex => _logger.WorkItemDetailFetchFailed(trimmedId, ex),
            notFoundMessage: $"Work item '{trimmedId}' was not found.",
            cancellationToken: cancellationToken);

        if (result.IsSuccess && result.Value is not null)
        {
            _logger.WorkItemDetailFetchSucceeded(result.Value.WorkItemId);
        }

        return result;
    }

    /// <inheritdoc />
    public async Task<ApiResult<WorkItemNotesDto>> GetWorkItemNotesAsync(
        string workItemId,
        int? limit = null,
        int? offset = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(workItemId))
        {
            return ApiResult<WorkItemNotesDto>.Failure("Work item identifier is required.");
        }

        var trimmedId = workItemId.Trim();
        var url = BuildNotesUrl(trimmedId, limit, offset);
        var result = await _httpClient.GetApiResultAsync<WorkItemNotesDto>(
            url,
            emptyPayloadMessage: "API returned an empty work item notes payload.",
            onFailure: ex => _logger.WorkItemNotesFetchFailed(trimmedId, ex),
            notFoundMessage: $"Work item '{trimmedId}' was not found.",
            cancellationToken: cancellationToken);

        if (result.IsSuccess && result.Value is not null)
        {
            _logger.WorkItemNotesFetchSucceeded(result.Value.WorkItemId, result.Value.Notes.Count, result.Value.TotalCount);
        }

        return result;
    }

    private static string BuildNotesUrl(string workItemId, int? limit, int? offset)
    {
        var baseUrl = $"api/work-items/{Uri.EscapeDataString(workItemId)}/notes";
        var queryParts = new List<string>(2);

        if (limit.HasValue)
        {
            queryParts.Add($"limit={limit.Value}");
        }

        if (offset.HasValue)
        {
            queryParts.Add($"offset={offset.Value}");
        }

        return queryParts.Count == 0 ? baseUrl : $"{baseUrl}?{string.Join('&', queryParts)}";
    }
}
