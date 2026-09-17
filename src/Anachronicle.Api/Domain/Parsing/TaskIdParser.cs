namespace Anachronicle.Api.Domain.Parsing;

/// <summary>
/// Provides utility methods for flexibly parsing and validating human-readable task identifiers into numeric IDs.
/// </summary>
public static class TaskIdParser
{
    /// <summary>
    /// Attempts to parse a task identifier string into a positive integer identifier.
    /// Supports standard formats such as "TSK-1", "tsk-1", "TSK1", "#1", and "1".
    /// </summary>
    /// <param name="input">The raw task identifier string to parse.</param>
    /// <param name="id">When this method returns, contains the positive integer identifier if parsing succeeded, or 0 if parsing failed.</param>
    /// <returns><see langword="true"/> if the input was successfully parsed into a positive task identifier; otherwise, <see langword="false"/>.</returns>
    public static bool TryParse(string? input, out int id)
    {
        id = 0;
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var span = input.AsSpan().Trim();

        if (span.StartsWith('#'))
        {
            span = span[1..].TrimStart();
        }
        else if (span.StartsWith("tsk", StringComparison.OrdinalIgnoreCase))
        {
            span = span[3..];
            if (span.StartsWith('-'))
            {
                span = span[1..];
            }

            span = span.TrimStart();
        }

        if (int.TryParse(span, out var parsedId) && parsedId > 0)
        {
            id = parsedId;
            return true;
        }

        return false;
    }
}
