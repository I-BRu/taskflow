using FluentValidation;
using TaskFlowPlus.Application.Tasks.Requests;

namespace TaskFlowPlus.Api.Validation;

public class UpdateTaskRequestValidator : AbstractValidator<UpdateTaskRequest>
{
  public UpdateTaskRequestValidator()
  {
    RuleFor(x => x.Title)
      .NotEmpty()
      .Length(1, 200);

    RuleFor(x => x.Description)
      .MaximumLength(1000);

    RuleFor(x => x.Deadline)
      .NotEqual(default(DateTime))
      .Must(d => d.Date >= DateTime.UtcNow.Date)
      .WithMessage("Deadline must be today or in the future (UTC).");

    When(x => x.Status.HasValue, () =>
    {
      RuleFor(x => x.Status!.Value).IsInEnum();
    });
  }
}

