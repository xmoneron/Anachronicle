using Anachronicle.Api.Infrastructure.Logging;
using Microsoft.EntityFrameworkCore;

namespace Anachronicle.Api.Infrastructure.Persistence;

/// <summary>
/// Handles database schema migrations on application startup.
/// </summary>
public static class DatabaseInitializer
{
    /// <summary>
    /// Applies all pending EF Core migrations to the PostgreSQL database.
    /// </summary>
    /// <param name="serviceProvider">The root service provider.</param>
    /// <param name="logger">The application logger.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    public static async Task InitializeDatabaseAsync(IServiceProvider serviceProvider, ILogger logger)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AnachronicleDbContext>();

        logger.ApplyingDatabaseMigrations();
        await dbContext.Database.MigrateAsync();
        logger.DatabaseReady();
    }
}
