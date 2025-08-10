using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagment.Application.Projects.Queries.TaskQueries.GetAllTasks;

namespace TaskManagment.Application.Projects.Queries.TaskQueries.GetDeveloperTasks
{
    public record GetDeveloperTasksQuery : IRequest<List<GetDeveloperTasksDto>>
    {
        public int ProjectId { get; set; }
        public int DeveloperId {  get; set; }
    }
}
