using System.Net;

namespace Anachronicle.Client;

/// <summary>
/// Represents the outcome of an HTTP call to the Anachronicle API.
/// </summary>
/// <typeparam name="T">The payload type returned on success.</typeparam>
/// <param name="IsSuccess">Indicates whether the API call succeeded.</param>
/// <param name="Value">The deserialized response payload when successful, or <see langword="default"/> on failure.</param>
/// <param name="StatusCode">The HTTP status code returned by the server, if a response was received.</param>
/// <param name="ErrorMessage">An optional error message describing the failure.</param>
public sealed record ApiResult<T>(
    bool IsSuccess,
    T? Value,
    HttpStatusCode? StatusCode = null,
    string? ErrorMessage = null)
{
    /// <summary>
    /// Gets a value indicating whether the server returned HTTP 404 Not Found.
    /// </summary>
    public bool IsNotFound => StatusCode == HttpStatusCode.NotFound;

    /// <summary>
    /// Creates a successful <see cref="ApiResult{T}"/> with the specified payload.
    /// </summary>
    /// <param name="value">The deserialized payload.</param>
    /// <param name="statusCode">The HTTP status code (defaults to <see cref="HttpStatusCode.OK"/>).</param>
    /// <returns>A successful <see cref="ApiResult{T}"/> instance.</returns>
    public static ApiResult<T> Success(T value, HttpStatusCode statusCode = HttpStatusCode.OK) =>
        new(true, value, statusCode);

    /// <summary>
    /// Creates a failed <see cref="ApiResult{T}"/> with the specified error details.
    /// </summary>
    /// <param name="errorMessage">A description of the failure.</param>
    /// <param name="statusCode">The HTTP status code, if available.</param>
    /// <returns>A failed <see cref="ApiResult{T}"/> instance.</returns>
    public static ApiResult<T> Failure(string errorMessage, HttpStatusCode? statusCode = null) =>
        new(false, default, statusCode, errorMessage);
}
