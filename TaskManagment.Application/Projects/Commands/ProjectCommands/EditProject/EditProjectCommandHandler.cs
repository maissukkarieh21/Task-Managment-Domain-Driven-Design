using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagment.Domain.Aggregates.ProjectAggregate;

namespace TaskManagment.Application.Projects.Commands.ProjectCommands.EditProject
{
    public class EditProjectCommandHandler : IRequestHandler<EditProjectCommand, Unit>
    {
        private readonly IProjectRepository _projectRepository;

        public EditProjectCommandHandler(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;

        }

        public async Task<Unit> Handle(EditProjectCommand request, CancellationToken cancellationToken)
        {

            var existingProject = await _projectRepository.GetProjectByIdAsync(request.Id);
            existingProject.EditProjectInfo(request.Id, request.ProjectName, request.ProjectDescription);
            await _projectRepository.EditProjectAsync(existingProject);
            return Unit.Value;
        }
    }
}
