namespace Anachronicle.Api.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

public class AnachronicleDbContext : DbContext
{
    public AnachronicleDbContext(DbContextOptions<AnachronicleDbContext> options)
        : base(options)
    {
    }

    public DbSet<ServerDiagnosticRecord> DiagnosticRecords => Set<ServerDiagnosticRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ServerDiagnosticRecord>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TimestampUtc).IsRequired();
            entity.Property(e => e.Status).IsRequired().HasMaxLength(64);
        });
    }
}

public class ServerDiagnosticRecord
{
    public int Id { get; set; }
    public DateTimeOffset TimestampUtc { get; set; }
    public string Status { get; set; } = string.Empty;
}
