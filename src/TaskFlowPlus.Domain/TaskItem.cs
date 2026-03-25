namespace TaskFlowPlus.Domain;

public class TaskItem
{
  public int Id { get; set; }

  public string Title { get; set; } = string.Empty;

  public string? Description { get; set; }

  // Deadline is stored as a DateTime (no timezone assumptions).
  public DateTime Deadline { get; set; }

  public TaskStatus Status { get; set; } = TaskStatus.Pending;

  public TaskPriority Priority { get; set; } = TaskPriority.Medium;

  public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
  public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}

