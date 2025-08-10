using MediatR;

namespace TaskManagment.Application.Projects.Commands.TaskCommands.DeleteTask
{
    public class DeleteTaskCommand : IRequest<Unit>
    {
        public int ProjectId { get; set; }
        public int SprintId { get; set; }
        public int TaskId { get; set; }

    }
}
