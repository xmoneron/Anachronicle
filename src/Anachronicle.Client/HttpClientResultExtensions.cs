using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Anachronicle.Client;

internal static class HttpClientResultExtensions
{
    private static readonly JsonSerializerOptions JsonOptions = JsonSerializerOptions.Web;

    public static Uri NormalizeBaseAddress(this Uri baseAddress) =>
        new(baseAddress.AbsoluteUri.TrimEnd('/') + "/");

    public static async Task<ApiResult<T>> GetApiResultAsync<T>(
        this HttpClient httpClient,
        string url,
        string emptyPayloadMessage,
        Action<Exception> onFailure,
        string? notFoundMessage = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await httpClient.GetAsync(url, cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound && notFoundMessage is not null)
            {
                return ApiResult<T>.Failure(notFoundMessage, HttpStatusCode.NotFound);
            }

            if (!response.IsSuccessStatusCode)
            {
                return ApiResult<T>.Failure($"API returned HTTP {(int)response.StatusCode}.", response.StatusCode);
            }

            var payload = await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
            return payload is null
                ? ApiResult<T>.Failure(emptyPayloadMessage, response.StatusCode)
                : ApiResult<T>.Success(payload, response.StatusCode);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            onFailure(ex);
            return ApiResult<T>.Failure(ex.Message);
        }
    }
}
