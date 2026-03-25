using TaskFlowPlus.Domain;

namespace TaskFlowPlus.Application.Tasks;

public class TaskServiceOptions
{
  public TaskPriority PriorityFallback { get; set; } = TaskPriority.Medium;
}

