using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagment.Domain.Aggregates.ProjectAggregate
{
    public interface IProjectRepository
    {
        Task<Project> CreateProjectAsync(Project CreateProject);
        Task DeleteProjectAsync(Project deleteProject);
        Task EditProjectAsync(Project editProjectInfo);
        Task<List<Project>> GetAlProjectsAsync();
        Task<Project> GetProjectByIdAsync(int projectId);
        Task<Project> GetAllSprintsByProjectIdAsync(int projectId);
        Task<Project> GetAllTasksByProjectIdAsync(int projectId);
    }
}
