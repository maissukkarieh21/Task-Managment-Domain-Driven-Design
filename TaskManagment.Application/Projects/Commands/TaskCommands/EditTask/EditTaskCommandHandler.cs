using MediatR;
using TaskManagment.Domain.Aggregates.ProjectAggregate;

namespace TaskManagment.Application.Projects.Commands.TaskCommands.EditTask
{
    public class EditTaskCommandHandler : IRequestHandler<EditTaskCommand, Unit>
    {

        private readonly IProjectRepository _projectRepository;

        public EditTaskCommandHandler(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        public async Task<Unit> Handle(EditTaskCommand request, CancellationToken cancellationToken)
        {
            var project = await _projectRepository.GetAllTasksByProjectIdAsync(request.ProjectId);

            if (project != null)
            {
                var sprint = project.Sprints.FirstOrDefault(s => s.Id == request.SprintId);

                if (sprint != null)
                {
                    sprint.EditTaskInfo(request?.TaskTitle, request?.TaskDescription, request?.TaskDuration, request.SprintId, request.DeveloperId,request.Id);
                    await _projectRepository.EditProjectAsync(project);
                }
                else
                {
                    Console.WriteLine("Sprint id not found");
                    Console.WriteLine($"Deleting task {request.Id} from sprint {request.SprintId} in project {request.ProjectId}");
                }
            }
            else
            {
                Console.WriteLine("project not found");
                Console.WriteLine($"Deleting task {request.Id} from sprint {request.SprintId} in project {request.ProjectId}");
            }

            return Unit.Value;
        }
    }
}
