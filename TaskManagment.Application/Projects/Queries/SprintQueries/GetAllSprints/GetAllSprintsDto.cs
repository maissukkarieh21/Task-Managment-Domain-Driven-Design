using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagment.Application.Projects.Queries.SprintQueries.GetAllSprints
{
    public class GetAllSprintsDto
    {
        public int Id { get; set; }
        public string? SprintTitle { get; set; }

        public string? SprintDescription { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? ProjectId { get; set; }
        public string? ProjectName { get; set; }

    }
}
