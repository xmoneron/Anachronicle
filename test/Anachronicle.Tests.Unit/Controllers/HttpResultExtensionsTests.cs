using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Controllers.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;
using Result = Anachronicle.Api.Common.Results.Result;

namespace Anachronicle.Tests.Unit.Controllers;

/// <summary>
/// Unit tests verifying HTTP status code mapping in <see cref="HttpResultExtensions"/>.
/// </summary>
public class HttpResultExtensionsTests
{
    private sealed class StubController : ControllerBase
    {
    }

    private static StubController CreateController() => new()
    {
        ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
    };

    [Fact]
    public void ToActionResult_WhenTypedResultSucceeds_ReturnsOkWithValue()
    {
        // Arrange
        var controller = CreateController();
        var result = Result<string>.Success("payload");

        // Act
        var actionResult = result.ToActionResult(controller);

        // Assert
        var ok = actionResult.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be("payload");
    }

    [Fact]
    public void ToActionResult_WhenUntypedResultSucceeds_ReturnsNoContent()
    {
        // Arrange
        var controller = CreateController();
        var result = Result.Success();

        // Act
        var actionResult = result.ToActionResult(controller);

        // Assert
        actionResult.Should().BeOfType<NoContentResult>();
    }

    [Theory]
    [InlineData(ErrorType.Validation, StatusCodes.Status400BadRequest)]
    [InlineData(ErrorType.NotFound, StatusCodes.Status404NotFound)]
    [InlineData(ErrorType.Conflict, StatusCodes.Status409Conflict)]
    [InlineData(ErrorType.Failure, StatusCodes.Status500InternalServerError)]
    public void ToActionResult_WhenFailure_MapsErrorTypeToProblemDetailsStatusCode(
        ErrorType errorType,
        int expectedStatusCode)
    {
        // Arrange
        var controller = CreateController();
        var error = new Error("Test.Code", "Test detail", errorType);
        Result<string> result = error;

        // Act
        var actionResult = result.ToActionResult(controller);

        // Assert
        var objectResult = actionResult.Should().BeOfType<ObjectResult>().Subject;
        objectResult.StatusCode.Should().Be(expectedStatusCode);
        var problem = objectResult.Value.Should().BeOfType<ProblemDetails>().Subject;
        problem.Title.Should().Be("Test.Code");
        problem.Detail.Should().Be("Test detail");
    }
}
