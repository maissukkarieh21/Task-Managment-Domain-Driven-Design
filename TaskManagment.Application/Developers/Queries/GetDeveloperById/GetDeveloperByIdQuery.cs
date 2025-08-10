using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagment.Domain.Aggregates.DeveloperAggregate;

namespace TaskManagment.Application.Developers.Queries.GetDeveloperById
{
    public class GetDeveloperByIdQuery : IRequest<GetDeveloperByIdDto>
    {
        public int DeveloperId { get; set; }
    }
}
