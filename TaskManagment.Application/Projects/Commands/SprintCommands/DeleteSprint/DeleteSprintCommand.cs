using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagment.Application.Projects.Commands.SprintCommands.DeleteSprint
{
    public class DeleteSprintCommand : IRequest<Unit>
    {
        public int ProjectId { get; set; }

        public int SprintId { get; set; }
    }
}
