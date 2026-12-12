using Anachronicle.Api.Common.Results;
using Microsoft.AspNetCore.Mvc;
using Result = Anachronicle.Api.Common.Results.Result;

namespace Anachronicle.Api.Controllers.Extensions;

/// <summary>
/// Provides extension methods for converting operation results into ASP.NET Core <see cref="IActionResult"/> responses.
/// </summary>
public static class HttpResultExtensions
{
    /// <summary>
    /// Converts a typed <see cref="Result{TValue}"/> into an HTTP 200 OK response or a mapped RFC 7807 <see cref="ProblemDetails"/> error response.
    /// </summary>
    /// <typeparam name="TValue">The type of the successful result payload.</typeparam>
    /// <param name="result">The result instance to convert.</param>
    /// <param name="controller">The controller instance used to build the HTTP response.</param>
    /// <returns>An <see cref="IActionResult"/> representing either HTTP 200 OK or an error response.</returns>
    public static IActionResult ToActionResult<TValue>(
        this Result<TValue> result,
        ControllerBase controller)
    {
        if (result.IsFailure)
        {
            return ToProblemResult(result.Error, controller);
        }

        return controller.Ok(result.Value);
    }

    /// <summary>
    /// Converts a parameterless <see cref="Result"/> into an HTTP 204 No Content response or a mapped RFC 7807 <see cref="ProblemDetails"/> error response.
    /// </summary>
    /// <param name="result">The result instance to convert.</param>
    /// <param name="controller">The controller instance used to build the HTTP response.</param>
    /// <returns>An <see cref="IActionResult"/> representing either HTTP 204 No Content or an error response.</returns>
    public static IActionResult ToActionResult(
        this Result result,
        ControllerBase controller)
    {
        if (result.IsFailure)
        {
            return ToProblemResult(result.Error, controller);
        }

        return controller.NoContent();
    }

    private static IActionResult ToProblemResult(Error error, ControllerBase controller)
    {
        var statusCode = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        return controller.Problem(
            statusCode: statusCode,
            title: error.Code,
            detail: error.Message);
    }
}
