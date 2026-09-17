using Anachronicle.Api.Infrastructure.Logging;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Anachronicle.Api.Infrastructure.Persistence;

/// <summary>
/// Handles database directory creation and schema migrations on application startup.
/// </summary>
public static class DatabaseInitializer
{
    /// <summary>
    /// Ensures the database directory exists and applies all pending EF Core migrations.
    /// </summary>
    /// <param name="serviceProvider">The root service provider.</param>
    /// <param name="logger">The application logger.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    public static async Task InitializeDatabaseAsync(IServiceProvider serviceProvider, ILogger logger)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AnachronicleDbContext>();

        var connectionString = dbContext.Database.GetConnectionString();
        if (!string.IsNullOrEmpty(connectionString))
        {
            var builder = new SqliteConnectionStringBuilder(connectionString);
            if (!string.IsNullOrEmpty(builder.DataSource) && builder.DataSource != ":memory:")
            {
                var directory = Path.GetDirectoryName(builder.DataSource);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    logger.CreatingDatabaseDirectory(directory);
                    Directory.CreateDirectory(directory);
                }
            }
        }

        logger.ApplyingDatabaseMigrations();
        await dbContext.Database.MigrateAsync();
        logger.DatabaseReady();
    }
}
