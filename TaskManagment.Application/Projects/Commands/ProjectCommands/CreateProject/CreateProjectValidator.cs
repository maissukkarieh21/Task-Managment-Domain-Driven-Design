using FluentValidation;


namespace TaskManagment.Application.Projects.Commands.ProjectCommands.CreateProject
{
    public class CreateProjectValidator : AbstractValidator<CreateProjectCommand>
    {
        public CreateProjectValidator() 
        {
            RuleFor(x => x.ProjectName)
               .NotEmpty().WithMessage("Project name is required.")
               .MaximumLength(50).WithMessage("Project name cannot exceed 50 characters.");

            RuleFor(x => x.ProjectDescription)
               .NotEmpty().WithMessage("Project description is required.")
               .MaximumLength(200).WithMessage("Project description cannot exceed 200 characters.");
        }
    }
}
