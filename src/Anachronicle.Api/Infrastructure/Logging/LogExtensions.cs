namespace Anachronicle.Api.Infrastructure.Logging;

/// <summary>
/// Provides strongly-typed, high-performance logger extensions using source generators.
/// </summary>
public static partial class LogExtensions
{
    /// <summary>
    /// Logs a warning when the database connection check fails during health inspection.
    /// </summary>
    [LoggerMessage(EventId = 1, Level = LogLevel.Warning, Message = "Failed to connect to SQLite database during health check")]
    public static partial void DatabaseHealthCheckFailed(this ILogger logger, Exception exception);

    /// <summary>
    /// Logs an informational message when creating the directory for the SQLite database.
    /// </summary>
    [LoggerMessage(EventId = 2, Level = LogLevel.Information, Message = "Creating directory for SQLite database: {Directory}")]
    public static partial void CreatingDatabaseDirectory(this ILogger logger, string directory);

    /// <summary>
    /// Logs an informational message when applying pending SQLite database migrations.
    /// </summary>
    [LoggerMessage(EventId = 3, Level = LogLevel.Information, Message = "Applying SQLite database migrations...")]
    public static partial void ApplyingDatabaseMigrations(this ILogger logger);

    /// <summary>
    /// Logs an informational message when the SQLite database is ready.
    /// </summary>
    [LoggerMessage(EventId = 4, Level = LogLevel.Information, Message = "SQLite database is ready.")]
    public static partial void DatabaseReady(this ILogger logger);
}
