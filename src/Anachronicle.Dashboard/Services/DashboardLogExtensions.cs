namespace Anachronicle.Dashboard.Services;

/// <summary>
/// Provides strongly-typed, high-performance logger extensions for dashboard services.
/// </summary>
public static partial class DashboardLogExtensions
{
    /// <summary>
    /// Logs a warning when connecting to the Anachronicle API fails.
    /// </summary>
    [LoggerMessage(EventId = 101, Level = LogLevel.Warning, Message = "Failed to connect to Anachronicle API")]
    public static partial void ApiConnectionFailed(this ILogger logger, Exception exception);
}
