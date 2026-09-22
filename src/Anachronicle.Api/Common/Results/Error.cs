namespace Anachronicle.Api.Common.Results;

/// <summary>
/// Represents an operational or validation failure with a machine-readable code and a human-readable message.
/// </summary>
/// <param name="Code">The unique identifier code for this error.</param>
/// <param name="Message">The detailed message explaining the error.</param>
public record Error(string Code, string Message)
{

    /// <summary>
    /// Creates a validation failure error.
    /// </summary>
    /// <param name="code">The validation error code.</param>
    /// <param name="message">The validation failure explanation.</param>
    /// <returns>A new <see cref="Error"/> configured for validation failures.</returns>
    public static Error Validation(string code, string message) => new(code, message);

    /// <summary>
    /// Creates a not found failure error.
    /// </summary>
    /// <param name="code">The not found error code.</param>
    /// <param name="message">The not found explanation.</param>
    /// <returns>A new <see cref="Error"/> configured for not found failures.</returns>
    public static Error NotFound(string code, string message) => new(code, message);
}
