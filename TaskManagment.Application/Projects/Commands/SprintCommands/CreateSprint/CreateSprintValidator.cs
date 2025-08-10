using FluentValidation;


namespace TaskManagment.Application.Projects.Commands.SprintCommands.CreateSprint
{
    public class CreateSprintValidator : AbstractValidator<CreateSprintCommand>
    {
        public CreateSprintValidator()
        {
            RuleFor(x => x.SprintTitle)
               .NotEmpty().WithMessage("Sprint title is required.")
               .MaximumLength(50).WithMessage("Sprint title cannot exceed 50 characters.");

            RuleFor(x => x.SprintDescription)
               .NotEmpty().WithMessage("Sprint description is required.")
               .MaximumLength(200).WithMessage("Sprint description cannot exceed 200 characters.");

            RuleFor(x => x.StartDate)
               .NotEmpty().WithMessage("Start date is required.");

            RuleFor(x => x.EndDate)
               .NotEmpty().WithMessage("End date is required.");
        }
    }
}
