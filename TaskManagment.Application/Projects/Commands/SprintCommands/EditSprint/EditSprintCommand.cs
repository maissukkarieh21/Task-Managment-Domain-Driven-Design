using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagment.Application.Projects.Commands.SprintCommands.EditSprint
{
    public class EditSprintCommand : IRequest<Unit>
    {
        public int ProjectId { get; set; }
        public int Id { get; set; }
        public string? SprintTitle { get; set; }
        public string? SprintDescription { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
