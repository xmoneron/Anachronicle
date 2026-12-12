using Anachronicle.Dashboard.Services;
using FluentAssertions;
using Xunit;

namespace Anachronicle.Tests.Unit.Dashboard;

/// <summary>
/// Unit tests verifying safe Markdown rendering and XSS sanitization in <see cref="MarkdownRenderer"/>.
/// </summary>
public class MarkdownRendererTests
{
    private readonly MarkdownRenderer _renderer = new();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ToSafeHtml_WhenNullOrWhitespace_ReturnsEmptyString(string? input)
    {
        // Act
        var html = _renderer.ToSafeHtml(input);

        // Assert
        html.Should().BeEmpty();
    }

    [Fact]
    public void ToSafeHtml_RendersStandardMarkdown_AndEscapesRawHtmlTags()
    {
        // Arrange
        var markdown = "## Notes\n\nChecked `AuthService.cs` with **bold** text.\n\n<script>alert('xss')</script>";

        // Act
        var html = _renderer.ToSafeHtml(markdown);

        // Assert
        html.Should().Contain("<h2>Notes</h2>");
        html.Should().Contain("<code>AuthService.cs</code>");
        html.Should().Contain("<strong>bold</strong>");
        html.Should().NotContain("<script>");
        html.Should().Contain("&lt;script&gt;");
    }

    [Fact]
    public void ToSafeHtml_StripsUnsafeUrlSchemesSuchAsJavaScript()
    {
        // Arrange
        var markdown = "[Bad](javascript:alert(1)) <javascript:alert(2)> [Data](data:text/html,<script>x</script>) [Good](https://example.com) [Mail](mailto:dev@example.com) [Anchor](#section)";

        // Act
        var html = _renderer.ToSafeHtml(markdown);

        // Assert
        html.Should().NotContain("javascript:");
        html.Should().NotContain("data:text/html");
        html.Should().Contain("href=\"#\"");
        html.Should().Contain("href=\"https://example.com\"");
        html.Should().Contain("href=\"mailto:dev@example.com\"");
        html.Should().Contain("href=\"#section\"");
    }
}
