using MediatR;
using TaskManagment.Domain.Aggregates.ProjectAggregate;

namespace TaskManagment.Application.Projects.Commands.SprintCommands.DeleteSprint
{
    public class DeleteSprintCommandHandler : IRequestHandler<DeleteSprintCommand, Unit>
    {
        private readonly IProjectRepository _projectRepository;

        public DeleteSprintCommandHandler(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;

        }
        public async Task<Unit> Handle(DeleteSprintCommand request, CancellationToken cancellationToken)
        {
            var project = await _projectRepository.GetAllSprintsByProjectIdAsync(request.ProjectId);

            var sprint = project?.Sprints?.FirstOrDefault(s => s.Id == request.SprintId);

            project?.DeleteSprint(request.SprintId);

            await _projectRepository.EditProjectAsync(project);

            return Unit.Value;
        }
    }

}
