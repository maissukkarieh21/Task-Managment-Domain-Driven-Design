using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagment.Domain.Aggregates.ProjectAggregate;

namespace TaskManagment.Application.Projects.Queries.SprintQueries.GetSprintById
{
    public class GetSprintByIdQuery : IRequest<GetSprintByIdDto>
    {
        public int SprintId { get; set; }
        public int ProjectId { get; set; }
    }
}
