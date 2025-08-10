using MediatR;
using TaskManagment.Domain.Aggregates.ProjectAggregate;

namespace TaskManagment.Application.Projects.Commands.TaskCommands.DeleteTask
{
    public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand, Unit>
    {
        private readonly IProjectRepository _projectRepository;

        public DeleteTaskCommandHandler(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;

        }
        public async Task<Unit> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
        {

            var project = await _projectRepository.GetAllTasksByProjectIdAsync(request.ProjectId);

            if (project != null)
            {
                var sprint = project.Sprints.FirstOrDefault(s => s.Id == request.SprintId);

                if (sprint != null)
                {
                    sprint.RemoveTask(request.TaskId);
                    await _projectRepository.EditProjectAsync(project); 
                }
                else
                {
                    Console.WriteLine("Sprint id not found");
                    Console.WriteLine($"Deleting task {request.TaskId} from sprint {request.SprintId} in project {request.ProjectId}");
                }
            }
            else
            {
                Console.WriteLine("project not found");
                Console.WriteLine($"Deleting task {request.TaskId} from sprint {request.SprintId} in project {request.ProjectId}");
            }

            return Unit.Value;
        }
    }
}
