using MediatR;
using TaskManagment.Domain.Aggregates.ProjectAggregate;

namespace TaskManagment.Application.Projects.Commands.TaskCommands.CreateTask
{
    public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, Unit>
    {
        private readonly IProjectRepository _projectRepository;

        public CreateTaskCommandHandler(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        public async Task<Unit> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
        {
            var projectById = await _projectRepository.GetAllTasksByProjectIdAsync(Convert.ToInt32(request.ProjectId));

            var taskObj = new Tasks(request.TaskTitle, request.TaskDescription, request.TaskDuration, request.SprintId, request.DeveloperId);
            projectById.AddTask(request.SprintId, taskObj);

            await _projectRepository.EditProjectAsync(projectById);

            return Unit.Value;
        }
    }
}
