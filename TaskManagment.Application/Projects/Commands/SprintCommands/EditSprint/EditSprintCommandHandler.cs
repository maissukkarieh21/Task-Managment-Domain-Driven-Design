using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagment.Domain.Aggregates.ProjectAggregate;

namespace TaskManagment.Application.Projects.Commands.SprintCommands.EditSprint
{
    public class EditSprintCommandHandler : IRequestHandler<EditSprintCommand, Unit>
    {
        private readonly IProjectRepository _projectRepository;

        public EditSprintCommandHandler(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        public async Task<Unit> Handle(EditSprintCommand request, CancellationToken cancellationToken)
        {
            var projectById = await _projectRepository.GetAllSprintsByProjectIdAsync(request.ProjectId);

            projectById?.EditSprintInfo(request.Id, request?.SprintTitle, request?.SprintDescription, request?.StartDate, request?.EndDate);

            await _projectRepository.EditProjectAsync(projectById);

            Console.WriteLine(projectById);
            return Unit.Value;
        }
    }
}
