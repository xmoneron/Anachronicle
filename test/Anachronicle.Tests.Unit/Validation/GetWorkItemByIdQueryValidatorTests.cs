using Anachronicle.Api.Application.WorkItems.Queries.GetWorkItemById;
using FluentValidation.TestHelper;
using Xunit;

namespace Anachronicle.Tests.Unit.Validation;

/// <summary>
/// Unit tests for <see cref="GetWorkItemByIdQueryValidator"/>.
/// </summary>
public class GetWorkItemByIdQueryValidatorTests
{
    private readonly GetWorkItemByIdQueryValidator _validator = new();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("WRK-0")]
    [InlineData("WRK--1")]
    [InlineData("INVALID")]
    [InlineData("ABC-12")]
    public void Validate_WhenWorkItemIdIsNullOrEmptyOrInvalid_HasValidationError(string? invalidWorkItemId)
    {
        // Arrange
        var query = new GetWorkItemByIdQuery(invalidWorkItemId!);

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.WorkItemId);
    }

    [Theory]
    [InlineData("WRK-1")]
    [InlineData("wrk-42")]
    [InlineData("WRK12")]
    [InlineData("#7")]
    [InlineData("1")]
    [InlineData("  WRK-99  ")]
    public void Validate_WhenWorkItemIdFormatIsValid_HasNoValidationErrors(string validWorkItemId)
    {
        // Arrange
        var query = new GetWorkItemByIdQuery(validWorkItemId);

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
