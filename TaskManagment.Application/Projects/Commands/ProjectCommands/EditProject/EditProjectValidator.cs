using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagment.Application.Projects.Commands.ProjectCommands.CreateProject;

namespace TaskManagment.Application.Projects.Commands.ProjectCommands.EditProject
{
    public class EditProjectValidator : AbstractValidator<EditProjectCommand>
    {
        public EditProjectValidator()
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
