using Microsoft.EntityFrameworkCore;
using TaskFlowPlus.Domain;

namespace TaskFlowPlus.Infrastructure.Persistence;

public class TaskFlowDbContext : DbContext
{
  public TaskFlowDbContext(DbContextOptions<TaskFlowDbContext> options) : base(options)
  {
  }

  public DbSet<TaskItem> Tasks => Set<TaskItem>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<TaskItem>(entity =>
    {
      entity.ToTable("Tasks");

      entity.HasKey(e => e.Id);
      entity.Property(e => e.Id).ValueGeneratedOnAdd();

      entity.Property(e => e.Title)
        .HasMaxLength(200)
        .IsRequired();

      entity.Property(e => e.Description)
        .HasMaxLength(1000);

      entity.Property(e => e.Deadline)
        .IsRequired();

      // Store enums as ints for portability.
      entity.Property(e => e.Status)
        .HasConversion<int>()
        .IsRequired();

      entity.Property(e => e.Priority)
        .HasConversion<int>()
        .IsRequired();

      entity.Property(e => e.CreatedAt)
        .IsRequired();

      entity.Property(e => e.UpdatedAt)
        .IsRequired();

      entity.HasIndex(e => e.Deadline);
      entity.HasIndex(e => e.Status);
      entity.HasIndex(e => e.Priority);
    });
  }

  public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
  {
    var now = DateTimeOffset.UtcNow;

    foreach (var entry in ChangeTracker.Entries<TaskItem>())
    {
      if (entry.State == EntityState.Added)
      {
        entry.Entity.CreatedAt = now;
        entry.Entity.UpdatedAt = now;
      }
      else if (entry.State == EntityState.Modified)
      {
        entry.Entity.UpdatedAt = now;
      }
    }

    return await base.SaveChangesAsync(cancellationToken);
  }
}

