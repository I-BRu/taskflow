namespace TaskFlowPlus.Application.Tasks.Exceptions;

public class TaskNotFoundException : Exception
{
  public TaskNotFoundException(int id)
    : base($"Task with id '{id}' was not found.")
  {
    Id = id;
  }

  public int Id { get; }
}

