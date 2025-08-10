using MediatR;

namespace TaskManagment.Application.Projects.Commands.TaskCommands.CreateTask
{
    public class CreateTaskCommand : IRequest<Unit>
    {
        public string? TaskTitle { get; set; }
        public string? TaskDescription { get; set; }
        public string? TaskDuration { get; set; }
        public int ProjectId { get; set; }
        public int SprintId { get; set; }
        public int DeveloperId { get; set; }
    }
}
