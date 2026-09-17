namespace Anachronicle.Api.Infrastructure.Persistence;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

public static class DatabaseInitializer
{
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
                    logger.LogInformation("Creating directory for SQLite database: {Directory}", directory);
                    Directory.CreateDirectory(directory);
                }
            }
        }

        logger.LogInformation("Ensuring SQLite database is created...");
        await dbContext.Database.EnsureCreatedAsync();
        logger.LogInformation("SQLite database is ready.");
    }
}
