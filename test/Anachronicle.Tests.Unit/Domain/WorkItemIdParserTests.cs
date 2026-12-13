using Anachronicle.Api.Domain.Parsing;
using FluentAssertions;
using Xunit;

namespace Anachronicle.Tests.Unit.Domain;

/// <summary>
/// Unit tests verifying parsing accuracy and edge-case handling of <see cref="WorkItemIdParser"/>.
/// </summary>
public class WorkItemIdParserTests
{
    [Theory]
    [InlineData("WRK-1", 1)]
    [InlineData("wrk-42", 42)]
    [InlineData("Wrk-100", 100)]
    [InlineData("WRK1", 1)]
    [InlineData("wrk99", 99)]
    [InlineData("#1", 1)]
    [InlineData("#42", 42)]
    [InlineData("# 123", 123)]
    [InlineData("1", 1)]
    [InlineData("500", 500)]
    [InlineData("  WRK-5  ", 5)]
    [InlineData("  #7  ", 7)]
    public void TryParse_WithValidFormats_ReturnsTrueAndCorrectId(string input, int expectedId)
    {
        // Act
        var success = WorkItemIdParser.TryParse(input, out var id);

        // Assert
        success.Should().BeTrue();
        id.Should().Be(expectedId);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("WRK-0")]
    [InlineData("WRK--1")]
    [InlineData("WRK-")]
    [InlineData("WRK")]
    [InlineData("WRK-abc")]
    [InlineData("abc")]
    [InlineData("#")]
    [InlineData("#0")]
    [InlineData("# -5")]
    [InlineData("999999999999999999999999")]
    public void TryParse_WithInvalidFormats_ReturnsFalse(string? input)
    {
        // Act
        var success = WorkItemIdParser.TryParse(input, out var id);

        // Assert
        success.Should().BeFalse();
        id.Should().Be(0);
    }
}
