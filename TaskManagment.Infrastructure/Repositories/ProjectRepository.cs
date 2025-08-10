using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TaskManagment.Application.Projects.Queries.SprintQueries.GetAllSprints;
using TaskManagment.Application.Projects.Queries.TaskQueries.GetDeveloperTasks;
using TaskManagment.Domain.Aggregates.ProjectAggregate;
using TaskManagment.Infrastructure.DataAccess;

namespace TaskManagment.Infrastructure.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly AppDbContext _dbContext;
        private readonly IMapper _mapper;

        public ProjectRepository(AppDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<Project> CreateProjectAsync(Project createProject)
        {
            _dbContext.Projects.Add(createProject);
            await _dbContext.SaveChangesAsync();
            return createProject;
        }

        public async Task DeleteProjectAsync(Project deleteProject)
        {
            _dbContext.Projects.Remove(deleteProject);
            await _dbContext.SaveChangesAsync();
        }


        public async Task EditProjectAsync(Project editProjectInfo)
        {
            var projectEntity = await _dbContext.Projects.FindAsync(editProjectInfo.Id);

            if (projectEntity != null)
            {
                _mapper.Map(editProjectInfo, projectEntity);
                await _dbContext.SaveChangesAsync();
            }
            else
            {
                Console.WriteLine("Project not found");
            }
        }

        public async Task<List<Project>> GetAlProjectsAsync()
        {
            return await _dbContext.Projects.ToListAsync();
        }

        public async Task<Project> GetProjectByIdAsync(int projectId)
        {
            return await _dbContext.Projects.FirstOrDefaultAsync(d => d.Id == projectId);
        }

        public async Task<Project> GetAllSprintsByProjectIdAsync(int projectId)
        {
            return await _dbContext.Projects.Include(p => p.Sprints).FirstOrDefaultAsync(d => d.Id == projectId);
        }

        public async Task<Project> GetAllTasksByProjectIdAsync(int projectId)
        {
            return await _dbContext.Projects.Include(p => p.Sprints).ThenInclude(p => p._tasks).FirstOrDefaultAsync(d => d.Id == projectId);
        }
 
    }
}
