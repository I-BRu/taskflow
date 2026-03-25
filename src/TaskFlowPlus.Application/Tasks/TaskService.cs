using System.Net.Http;
using Microsoft.Extensions.Options;
using TaskFlowPlus.Application.Tasks.Exceptions;
using TaskFlowPlus.Application.Tasks.Interfaces;
using TaskFlowPlus.Application.Tasks.Requests;
using TaskFlowPlus.Domain;

namespace TaskFlowPlus.Application.Tasks;

public class TaskService : ITaskService
{
  private readonly ITaskRepository _repository;
  private readonly IPriorityPredictorClient _priorityPredictorClient;
  private readonly TaskServiceOptions _options;
  private readonly ILogger<TaskService> _logger;

  public TaskService(
    ITaskRepository repository,
    IPriorityPredictorClient priorityPredictorClient,
    IOptions<TaskServiceOptions> options,
    ILogger<TaskService> logger)
  {
    _repository = repository;
    _priorityPredictorClient = priorityPredictorClient;
    _options = options.Value;
    _logger = logger;
  }

  public async Task<TaskDto> CreateAsync(CreateTaskRequest request, CancellationToken cancellationToken)
  {
    var task = new TaskItem
    {
      Title = request.Title.Trim(),
      Description = request.Description?.Trim(),
      Deadline = request.Deadline,
      Status = request.Status ?? TaskStatus.Pending,
      Priority = _options.PriorityFallback
    };

    task.Priority = await PredictPrioritySafeAsync(task, cancellationToken);

    await _repository.AddAsync(task, cancellationToken);
    await _repository.SaveChangesAsync(cancellationToken);

    return ToDto(task);
  }

  public async Task<List<TaskDto>> GetAllAsync(CancellationToken cancellationToken)
  {
    var tasks = await _repository.GetAllAsync(cancellationToken);
    return tasks.Select(ToDto).ToList();
  }

  public async Task<TaskDto> GetByIdAsync(int id, CancellationToken cancellationToken)
  {
    var task = await _repository.GetByIdAsync(id, cancellationToken);
    if (task is null)
    {
      throw new TaskNotFoundException(id);
    }

    return ToDto(task);
  }

  public async Task<TaskDto> UpdateAsync(int id, UpdateTaskRequest request, CancellationToken cancellationToken)
  {
    var task = await _repository.GetByIdAsync(id, cancellationToken);
    if (task is null)
    {
      throw new TaskNotFoundException(id);
    }

    task.Title = request.Title.Trim();
    task.Description = request.Description?.Trim();
    task.Deadline = request.Deadline;
    if (request.Status.HasValue)
    {
      task.Status = request.Status.Value;
    }

    // Priority is always re-computed when saving.
    task.Priority = await PredictPrioritySafeAsync(task, cancellationToken);

    await _repository.UpdateAsync(task, cancellationToken);
    await _repository.SaveChangesAsync(cancellationToken);

    return ToDto(task);
  }

  public async Task DeleteAsync(int id, CancellationToken cancellationToken)
  {
    var task = await _repository.GetByIdAsync(id, cancellationToken);
    if (task is null)
    {
      throw new TaskNotFoundException(id);
    }

    await _repository.DeleteAsync(task, cancellationToken);
    await _repository.SaveChangesAsync(cancellationToken);
  }

  private async Task<TaskPriority> PredictPrioritySafeAsync(TaskItem task, CancellationToken cancellationToken)
  {
    try
    {
      return await _priorityPredictorClient.PredictPriorityAsync(task.Deadline, task.Title, task.Description, cancellationToken);
    }
    catch (Exception ex) when (
      ex is HttpRequestException ||
      ex is TaskCanceledException ||
      ex is InvalidOperationException ||
      ex is System.Text.Json.JsonException)
    {
      // If the Python service is down, fall back to a safe default and continue.
      _logger.LogWarning(ex, "Priority prediction failed; falling back to {Priority}", _options.PriorityFallback);
      return _options.PriorityFallback;
    }
  }

  private static TaskDto ToDto(TaskItem task) =>
    new()
    {
      Id = task.Id,
      Title = task.Title,
      Description = task.Description,
      Deadline = task.Deadline,
      Status = task.Status,
      Priority = task.Priority
    };
}

