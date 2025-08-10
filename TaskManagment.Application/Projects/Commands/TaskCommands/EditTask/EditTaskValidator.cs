using FluentValidation;

namespace TaskManagment.Application.Projects.Commands.TaskCommands.EditTask
{
    public class EditTaskValidator : AbstractValidator<EditTaskCommand>
    {
        public EditTaskValidator()
        {
            RuleFor(x => x.TaskTitle)
               .NotEmpty().WithMessage("Task title is required.")
               .MaximumLength(50).WithMessage("Task title cannot exceed 50 characters.");

            RuleFor(x => x.TaskDescription)
               .NotEmpty().WithMessage("Task description is required.")
               .MaximumLength(200).WithMessage("Task description cannot exceed 200 characters.");

            RuleFor(x => x.TaskDuration)
               .NotEmpty().WithMessage("Task duration is required.")
               .MaximumLength(100).WithMessage("Task title cannot exceed 100 characters.");
        }
    }
}
