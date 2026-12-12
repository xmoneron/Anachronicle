namespace Anachronicle.Dashboard.Services;

/// <summary>
/// Service for safely rendering raw Markdown content into sanitized HTML for dashboard display.
/// </summary>
public interface IMarkdownRenderer
{
    /// <summary>
    /// Converts Markdown text into sanitized HTML with raw HTML disabled and unsafe URL schemes stripped.
    /// </summary>
    /// <param name="markdown">The raw Markdown text to render.</param>
    /// <returns>Sanitized HTML suitable for rendering in a Blazor component.</returns>
    string ToSafeHtml(string? markdown);
}
