using System.ComponentModel.DataAnnotations;
using TaskFlowPlus.Domain;

namespace TaskFlowPlus.Application.Tasks.Requests;

public class CreateTaskRequest
{
  [Required]
  [StringLength(200, MinimumLength = 1)]
  public string Title { get; set; } = string.Empty;

  [StringLength(1000)]
  public string? Description { get; set; }

  [Required]
  public DateTime Deadline { get; set; }

  // Optional: if omitted, API will default to Pending.
  public TaskStatus? Status { get; set; }
}

