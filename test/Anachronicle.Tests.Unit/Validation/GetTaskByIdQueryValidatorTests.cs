using Xunit;

namespace Anachronicle.Tests.Unit.Validation;

/// <summary>
/// Unit tests for <c>GetTaskByIdQueryValidator</c>.
/// </summary>
public class GetTaskByIdQueryValidatorTests
{
    [Fact(Skip = "Walking skeleton — Step 2")]
    public Task Validate_WhenTaskIdIsNullOrEmptyOrInvalid_HasValidationError() => Task.CompletedTask;

    [Fact(Skip = "Walking skeleton — Step 2")]
    public Task Validate_WhenTaskIdFormatIsValid_HasNoValidationErrors() => Task.CompletedTask;
}
