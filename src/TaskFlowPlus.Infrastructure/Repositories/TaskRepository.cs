using Microsoft.EntityFrameworkCore;
using TaskFlowPlus.Application.Tasks.Interfaces;
using TaskFlowPlus.Domain;
using TaskFlowPlus.Infrastructure.Persistence;

namespace TaskFlowPlus.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
  private readonly TaskFlowDbContext _dbContext;

  public TaskRepository(TaskFlowDbContext dbContext)
  {
    _dbContext = dbContext;
  }

  public async Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken)
  {
    return await _dbContext.Tasks
      .AsNoTracking()
      .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
  }

  public async Task<List<TaskItem>> GetAllAsync(CancellationToken cancellationToken)
  {
    return await _dbContext.Tasks
      .AsNoTracking()
      .OrderBy(t => t.Deadline)
      .ToListAsync(cancellationToken);
  }

  public async Task AddAsync(TaskItem task, CancellationToken cancellationToken)
  {
    await _dbContext.Tasks.AddAsync(task, cancellationToken);
  }

  public Task UpdateAsync(TaskItem task, CancellationToken cancellationToken)
  {
    _dbContext.Tasks.Update(task);
    return Task.CompletedTask;
  }

  public Task DeleteAsync(TaskItem task, CancellationToken cancellationToken)
  {
    _dbContext.Tasks.Remove(task);
    return Task.CompletedTask;
  }

  public Task SaveChangesAsync(CancellationToken cancellationToken)
    => _dbContext.SaveChangesAsync(cancellationToken);
}

