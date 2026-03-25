using TaskFlowPlus.Domain;

namespace TaskFlowPlus.Application.Tasks.Interfaces;

public interface ITaskRepository
{
  TaskItem? GetByIdAsync(int id, CancellationToken cancellationToken);
  Task<List<TaskItem>> GetAllAsync(CancellationToken cancellationToken);
  Task AddAsync(TaskItem task, CancellationToken cancellationToken);
  Task UpdateAsync(TaskItem task, CancellationToken cancellationToken);
  Task DeleteAsync(TaskItem task, CancellationToken cancellationToken);
  Task SaveChangesAsync(CancellationToken cancellationToken);
}

