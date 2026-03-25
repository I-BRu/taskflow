using TaskFlowPlus.Domain;

namespace TaskFlowPlus.Application.Tasks;

public class TaskDto
{
  public int Id { get; set; }
  public string Title { get; set; } = string.Empty;
  public string? Description { get; set; }
  public DateTime Deadline { get; set; }
  public TaskStatus Status { get; set; }
  public TaskPriority Priority { get; set; }
}

