namespace Anachronicle.Api.Infrastructure.Logging;

/// <summary>
/// Provides strongly-typed, high-performance logger extensions using source generators.
/// </summary>
public static partial class LogExtensions
{
    /// <summary>
    /// Logs a warning when the database connection check fails during health inspection.
    /// </summary>
    [LoggerMessage(EventId = 1, Level = LogLevel.Warning, Message = "Failed to connect to PostgreSQL database during health check")]
    public static partial void DatabaseHealthCheckFailed(this ILogger logger, Exception exception);

    /// <summary>
    /// Logs an informational message when applying pending PostgreSQL database migrations.
    /// </summary>
    [LoggerMessage(EventId = 3, Level = LogLevel.Information, Message = "Applying PostgreSQL database migrations...")]
    public static partial void ApplyingDatabaseMigrations(this ILogger logger);

    /// <summary>
    /// Logs an informational message when the PostgreSQL database is ready.
    /// </summary>
    [LoggerMessage(EventId = 4, Level = LogLevel.Information, Message = "PostgreSQL database is ready.")]
    public static partial void DatabaseReady(this ILogger logger);
}
