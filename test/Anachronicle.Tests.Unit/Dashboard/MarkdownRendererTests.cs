using Xunit;

namespace Anachronicle.Tests.Unit.Dashboard;

/// <summary>
/// Unit tests verifying safe Markdown rendering and XSS sanitization in <c>MarkdownRenderer</c>.
/// </summary>
public class MarkdownRendererTests
{
    [Fact(Skip = "Walking skeleton — Step 4")]
    public void ToSafeHtml_WhenNullOrWhitespace_ReturnsEmptyString() { }

    [Fact(Skip = "Walking skeleton — Step 4")]
    public void ToSafeHtml_RendersStandardMarkdown_AndEscapesRawHtmlTags() { }

    [Fact(Skip = "Walking skeleton — Step 4")]
    public void ToSafeHtml_StripsUnsafeUrlSchemesSuchAsJavaScript() { }
}
