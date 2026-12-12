using Markdig;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace Anachronicle.Dashboard.Services;

/// <summary>
/// Renders raw Markdown content into sanitized HTML using Markdig with raw HTML disabled and URL scheme filtering.
/// </summary>
public sealed class MarkdownRenderer : IMarkdownRenderer
{
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
        .DisableHtml()
        .UsePipeTables()
        .UseTaskLists()
        .Build();

    /// <summary>
    /// Converts Markdown text into sanitized HTML with raw HTML disabled and unsafe URL schemes stripped.
    /// </summary>
    /// <param name="markdown">The raw Markdown text to render.</param>
    /// <returns>Sanitized HTML suitable for rendering in a Blazor component.</returns>
    public string ToSafeHtml(string? markdown)
    {
        if (string.IsNullOrWhiteSpace(markdown))
        {
            return string.Empty;
        }

        var document = Markdown.Parse(markdown, Pipeline);

        SanitizeUnsafeUrls(document);

        return document.ToHtml(Pipeline);
    }

    private static void SanitizeUnsafeUrls(MarkdownDocument document)
    {
        foreach (var link in document.Descendants<LinkInline>().Where(l => !IsSafeUrl(l.Url)))
        {
            link.Url = "#";
        }

        foreach (var autolink in document.Descendants<AutolinkInline>().Where(a => !a.IsEmail && !IsSafeUrl(a.Url)))
        {
            autolink.Url = "#";
        }
    }

    private static bool IsSafeUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return true;
        }

        var trimmed = url.Trim();

        // Allow fragment anchors and relative paths without schemes
        if (trimmed.StartsWith('#') || trimmed.StartsWith('/'))
        {
            return true;
        }

        if (Uri.TryCreate(trimmed, UriKind.RelativeOrAbsolute, out var uri))
        {
            if (!uri.IsAbsoluteUri)
            {
                // Reject scheme-like prefixes that failed absolute Uri parsing (e.g. obfuscated javascript:)
                return !trimmed.Contains(':');
            }

            return uri.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase)
                || uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)
                || uri.Scheme.Equals(Uri.UriSchemeMailto, StringComparison.OrdinalIgnoreCase);
        }

        return false;
    }
}
