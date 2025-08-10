using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagment.Domain.Aggregates.ProjectAggregate;

namespace TaskManagment.Application.Projects.Commands.SprintCommands.CreateSprint
{
    public class CreateSprintCommandHandler : IRequestHandler<CreateSprintCommand, Unit>
    {
        private readonly IProjectRepository _projectRepository;
        public CreateSprintCommandHandler(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;

        }
        public async Task<Unit> Handle(CreateSprintCommand request, CancellationToken cancellationToken)
        {

            var projectById = await _projectRepository.GetProjectByIdAsync(Convert.ToInt32(request.ProjectId));
            projectById.AddSprint(request.SprintTitle, request.SprintDescription, request.StartDate, request.EndDate);
            await _projectRepository.EditProjectAsync(projectById);
            //var sprint = new Sprint(sprintTitle, sprintDescription, startDate, endDate);
                return Unit.Value;
        }
    }
}
