using Anachronicle.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Anachronicle.Api.Infrastructure.Persistence;

/// <summary>
/// Entity Framework Core database context for Anachronicle persistence.
/// </summary>
public class AnachronicleDbContext : DbContext
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AnachronicleDbContext"/> class with the specified options.
    /// </summary>
    /// <param name="options">The database context configuration options.</param>
    public AnachronicleDbContext(DbContextOptions<AnachronicleDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Gets the database set for diagnostic records.
    /// </summary>
    public DbSet<ServerDiagnosticRecord> DiagnosticRecords => Set<ServerDiagnosticRecord>();

    /// <summary>
    /// Gets the database set for persistent tasks.
    /// </summary>
    public DbSet<TaskRecord> Tasks => Set<TaskRecord>();

    /// <summary>
    /// Gets the database set for checklist items associated with tasks.
    /// </summary>
    public DbSet<TodoItem> TodoItems => Set<TodoItem>();

    /// <summary>
    /// Gets the database set for chronological activity notes associated with tasks.
    /// </summary>
    public DbSet<TaskNote> TaskNotes => Set<TaskNote>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ServerDiagnosticRecord>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TimestampUtc).IsRequired();
            entity.Property(e => e.Status).IsRequired().HasMaxLength(64);
        });

        modelBuilder.Entity<TaskRecord>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Ignore(e => e.TaskId);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Objective).IsRequired();
            entity.Property(e => e.Type).HasConversion<string>().HasMaxLength(32).IsRequired();
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
            entity.Property(e => e.ContextSummary);
            entity.Property(e => e.CreatedAtUtc).IsRequired();
            entity.Property(e => e.UpdatedAtUtc).IsRequired();
            entity.Property(e => e.CompletedAtUtc);

            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.CreatedAtUtc);

            entity.HasOne(e => e.ParentTask)
                .WithMany(e => e.SubTasks)
                .HasForeignKey(e => e.ParentTaskId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.Todos)
                .WithOne(e => e.TaskRecord)
                .HasForeignKey(e => e.TaskRecordId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Notes)
                .WithOne(e => e.TaskRecord)
                .HasForeignKey(e => e.TaskRecordId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TodoItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Description).IsRequired();
            entity.Property(e => e.OrderIndex).IsRequired();
            entity.Property(e => e.IsCompleted).IsRequired();
            entity.Property(e => e.CreatedAtUtc).IsRequired();
            entity.Property(e => e.CompletedAtUtc);

            entity.HasIndex(e => e.TaskRecordId);
        });

        modelBuilder.Entity<TaskNote>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Content).IsRequired();
            entity.Property(e => e.Author).IsRequired().HasMaxLength(100);
            entity.Property(e => e.CreatedAtUtc).IsRequired();

            entity.HasIndex(e => new { e.TaskRecordId, e.CreatedAtUtc, e.Id });
        });
    }
}

/// <summary>
/// Represents a persistent diagnostic check or health ping record.
/// </summary>
public class ServerDiagnosticRecord
{
    /// <summary>
    /// Gets or sets the primary key identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the timestamp (UTC) of the diagnostic event.
    /// </summary>
    public DateTimeOffset TimestampUtc { get; set; }

    /// <summary>
    /// Gets or sets the status string of the diagnostic event.
    /// </summary>
    public string Status { get; set; } = string.Empty;
}
