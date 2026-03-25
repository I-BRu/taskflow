using TaskFlowPlus.Application.Tasks.Requests;

namespace TaskFlowPlus.Application.Tasks.Interfaces;

public interface ITaskService
{
  Task<TaskDto> CreateAsync(CreateTaskRequest request, CancellationToken cancellationToken);
  Task<List<TaskDto>> GetAllAsync(CancellationToken cancellationToken);
  Task<TaskDto> GetByIdAsync(int id, CancellationToken cancellationToken);
  Task<TaskDto> UpdateAsync(int id, UpdateTaskRequest request, CancellationToken cancellationToken);
  Task DeleteAsync(int id, CancellationToken cancellationToken);
}

