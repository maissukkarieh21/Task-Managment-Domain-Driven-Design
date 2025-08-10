using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagment.Application.Projects.Commands.SprintCommands.CreateSprint
{
    public class CreateSprintCommand : IRequest<Unit>
    {
        public string? SprintTitle { get; set; }
        public string? SprintDescription { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? ProjectId { get; set; }
    }
}
