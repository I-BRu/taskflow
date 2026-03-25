using TaskFlowPlus.Domain;

namespace TaskFlowPlus.Application.Tasks.Interfaces;

public interface IPriorityPredictorClient
{
  Task<TaskPriority> PredictPriorityAsync(DateTime deadline, string? title, string? description, CancellationToken cancellationToken);
}

