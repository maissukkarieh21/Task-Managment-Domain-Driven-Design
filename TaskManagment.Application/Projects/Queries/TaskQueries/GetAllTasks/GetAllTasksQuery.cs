using MediatR;
using TaskManagment.Domain.Aggregates.ProjectAggregate;

namespace TaskManagment.Application.Projects.Queries.TaskQueries.GetAllTasks
{
    public record GetAllTasksQuery : IRequest<List<GetAllTasksDto>>
    {
        public int ProjectId { get; set; }
        public int TaskId { get; set; }
    }
}
