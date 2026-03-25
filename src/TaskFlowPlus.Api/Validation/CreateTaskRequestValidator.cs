using FluentValidation;
using TaskFlowPlus.Application.Tasks.Requests;
using TaskFlowPlus.Domain;

namespace TaskFlowPlus.Api.Validation;

public class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
{
  public CreateTaskRequestValidator()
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
      RuleFor(x => x.Status!.Value)
        .IsInEnum();
    });
  }
}

