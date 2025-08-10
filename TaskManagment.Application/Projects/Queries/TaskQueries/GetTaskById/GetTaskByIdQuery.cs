using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagment.Domain.Aggregates.ProjectAggregate;

namespace TaskManagment.Application.Projects.Queries.TaskQueries.GetTaskById
{
    public class GetTaskByIdQuery : IRequest<GetTaskByIdDto>
    {
        public int TaskId { get; set; }
        public int ProjectId { get; set; }
    }
}
