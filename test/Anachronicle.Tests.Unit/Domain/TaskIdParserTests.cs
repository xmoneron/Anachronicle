using Anachronicle.Api.Domain.Parsing;
using FluentAssertions;
using Xunit;

namespace Anachronicle.Tests.Unit.Domain;

/// <summary>
/// Unit tests verifying parsing accuracy and edge-case handling of <see cref="TaskIdParser"/>.
/// </summary>
public class TaskIdParserTests
{
    [Theory]
    [InlineData("TSK-1", 1)]
    [InlineData("tsk-42", 42)]
    [InlineData("Tsk-100", 100)]
    [InlineData("TSK1", 1)]
    [InlineData("tsk99", 99)]
    [InlineData("#1", 1)]
    [InlineData("#42", 42)]
    [InlineData("# 123", 123)]
    [InlineData("1", 1)]
    [InlineData("500", 500)]
    [InlineData("  TSK-5  ", 5)]
    [InlineData("  #7  ", 7)]
    public void TryParse_WithValidFormats_ReturnsTrueAndCorrectId(string input, int expectedId)
    {
        // Act
        var success = TaskIdParser.TryParse(input, out var id);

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
    [InlineData("TSK-0")]
    [InlineData("TSK--1")]
    [InlineData("TSK-")]
    [InlineData("TSK")]
    [InlineData("TSK-abc")]
    [InlineData("abc")]
    [InlineData("#")]
    [InlineData("#0")]
    [InlineData("# -5")]
    [InlineData("999999999999999999999999")]
    public void TryParse_WithInvalidFormats_ReturnsFalse(string? input)
    {
        // Act
        var success = TaskIdParser.TryParse(input, out var id);

        // Assert
        success.Should().BeFalse();
        id.Should().Be(0);
    }
}
