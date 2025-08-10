using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagment.Application.Projects.Queries.SprintQueries.GetSprintById
{
    public class GetSprintByIdDto
    {
        public int Id { get; set; }
        public string? TaskTitle { get; set; }
        public string? TaskDescription { get; set; }
        public string? TaskDuration { get; set; }
        public int? ProjectId { get; set; }
        public int? SprintId { get; set; }
        public int? DeveloperId { get; set; }
        public string? ProjectName { get; set; }
    }
}
