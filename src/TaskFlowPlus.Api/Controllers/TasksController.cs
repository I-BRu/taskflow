using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlowPlus.Application.Tasks.Interfaces;
using TaskFlowPlus.Application.Tasks;
using TaskFlowPlus.Application.Tasks.Requests;

namespace TaskFlowPlus.Api.Controllers;

[ApiController]
[Authorize]
[Route("tasks")]
public class TasksController : ControllerBase
{
  private readonly ITaskService _taskService;

  public TasksController(ITaskService taskService)
  {
    _taskService = taskService;
  }

  [HttpPost]
  [ProducesResponseType(StatusCodes.Status201Created)]
  public async Task<ActionResult<TaskDto>> Create(
    [FromBody] CreateTaskRequest request,
    CancellationToken cancellationToken)
  {
    var created = await _taskService.CreateAsync(request, cancellationToken);
    return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
  }

  [HttpGet]
  [ProducesResponseType(StatusCodes.Status200OK)]
  public async Task<ActionResult<List<TaskDto>>> GetAll(CancellationToken cancellationToken)
  {
    var tasks = await _taskService.GetAllAsync(cancellationToken);
    return Ok(tasks);
  }

  [HttpGet("{id:int}")]
  [ProducesResponseType(StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<ActionResult<TaskDto>> GetById(int id, CancellationToken cancellationToken)
  {
    var task = await _taskService.GetByIdAsync(id, cancellationToken);
    return Ok(task);
  }

  [HttpPut("{id:int}")]
  [ProducesResponseType(StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<ActionResult<TaskDto>> Update(
    int id,
    [FromBody] UpdateTaskRequest request,
    CancellationToken cancellationToken)
  {
    var updated = await _taskService.UpdateAsync(id, request, cancellationToken);
    return Ok(updated);
  }

  [HttpDelete("{id:int}")]
  [ProducesResponseType(StatusCodes.Status204NoContent)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
  {
    await _taskService.DeleteAsync(id, cancellationToken);
    return NoContent();
  }
}

