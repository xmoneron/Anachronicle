namespace Anachronicle.Api.Common.Results;

/// <summary>
/// Categorizes the kind of operational or validation failure represented by an <see cref="Error"/>.
/// </summary>
public enum ErrorType
{
    /// <summary>
    /// A general or unexpected operational failure.
    /// </summary>
    Failure,

    /// <summary>
    /// A request or input validation failure.
    /// </summary>
    Validation,

    /// <summary>
    /// A requested resource could not be found.
    /// </summary>
    NotFound,

    /// <summary>
    /// A concurrency or state conflict prevented the operation from completing.
    /// </summary>
    Conflict
}

/// <summary>
/// Represents an operational or validation failure with a machine-readable code and a human-readable message.
/// </summary>
/// <param name="Code">The unique identifier code for this error.</param>
/// <param name="Message">The detailed message explaining the error.</param>
/// <param name="Type">The category of the error.</param>
public record Error(string Code, string Message, ErrorType Type = ErrorType.Failure)
{
    /// <summary>
    /// Creates a validation failure error.
    /// </summary>
    /// <param name="code">The validation error code.</param>
    /// <param name="message">The validation failure explanation.</param>
    /// <returns>A new <see cref="Error"/> configured for validation failures.</returns>
    public static Error Validation(string code, string message) => new(code, message, ErrorType.Validation);

    /// <summary>
    /// Creates a not found failure error.
    /// </summary>
    /// <param name="code">The not found error code.</param>
    /// <param name="message">The not found explanation.</param>
    /// <returns>A new <see cref="Error"/> configured for not found failures.</returns>
    public static Error NotFound(string code, string message) => new(code, message, ErrorType.NotFound);

    /// <summary>
    /// Creates a conflict failure error.
    /// </summary>
    /// <param name="code">The conflict error code.</param>
    /// <param name="message">The conflict explanation.</param>
    /// <returns>A new <see cref="Error"/> configured for conflict failures.</returns>
    public static Error Conflict(string code, string message) => new(code, message, ErrorType.Conflict);
}
