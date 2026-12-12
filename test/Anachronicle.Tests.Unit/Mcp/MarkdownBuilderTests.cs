using Anachronicle.Api.Mcp.Formatting;
using FluentAssertions;
using Xunit;

namespace Anachronicle.Tests.Unit.Mcp;

/// <summary>
/// Unit tests verifying fluent Markdown construction and LF line endings in <see cref="MarkdownBuilder"/>.
/// </summary>
public class MarkdownBuilderTests
{
    [Fact]
    public void Build_RendersHeadingsBulletsCheckboxesAndBlankLinesWithLf()
    {
        // Arrange
        var builder = new MarkdownBuilder()
            .Heading(1, "Title")
            .Bullet("Item 1")
            .BlankLine()
            .Heading(2, "Checklist")
            .Checkbox(true, "Done step")
            .Checkbox(false, "Pending step")
            .Line("Tail");

        var expected = string.Join('\n',
        [
            "# Title",
            "- Item 1",
            "",
            "## Checklist",
            "- [x] Done step",
            "- [ ] Pending step",
            "Tail"
        ]);

        // Act
        var markdown = builder.Build();

        // Assert
        markdown.Should().Be(expected);
        markdown.Should().NotContain("\r\n");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    public void Heading_WhenLevelOutOfRange_ThrowsArgumentOutOfRangeException(int invalidLevel)
    {
        // Arrange
        var builder = new MarkdownBuilder();

        // Act
        var act = () => builder.Heading(invalidLevel, "Invalid");

        // Assert
        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
