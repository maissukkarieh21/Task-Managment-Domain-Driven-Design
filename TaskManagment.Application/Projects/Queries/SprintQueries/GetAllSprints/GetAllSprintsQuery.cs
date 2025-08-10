using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagment.Domain.Aggregates.ProjectAggregate;

namespace TaskManagment.Application.Projects.Queries.SprintQueries.GetAllSprints
{
    public record GetAllSprintsQuery : IRequest<List<GetAllSprintsDto>>
    {
        public int ProjectId { get; set; }
    }

}
