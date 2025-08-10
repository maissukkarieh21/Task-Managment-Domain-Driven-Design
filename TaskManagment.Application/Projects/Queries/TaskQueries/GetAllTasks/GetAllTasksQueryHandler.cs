using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using TaskManagment.Application.Projects.Queries.TaskQueries.GetTaskById;
using TaskManagment.Domain.Aggregates.DeveloperAggregate;
using TaskManagment.Domain.Aggregates.ProjectAggregate;

namespace TaskManagment.Application.Projects.Queries.TaskQueries.GetAllTasks
{
    public class GetAllTasksQueryHandler : IRequestHandler<GetAllTasksQuery, List<GetAllTasksDto>>
    {
        private readonly IMapper _mapper;
        private readonly IProjectRepository _projectRepository;
        private readonly ILogger<GetAllTasksQueryHandler> _logger;
        private readonly IDeveloperRepository _developerRepository;

        public GetAllTasksQueryHandler(IProjectRepository projectRepository, IMapper mapper, ILogger<GetAllTasksQueryHandler> logger, IDeveloperRepository developerRepository)
        {
            _projectRepository = projectRepository;
            _mapper = mapper;
            _logger = logger;
            _developerRepository = developerRepository;
        }

        public async Task<List<GetAllTasksDto>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
        {

            var project = await _projectRepository.GetAllTasksByProjectIdAsync(request.ProjectId);
            var sprintTasks = project?.Sprints?.SelectMany(s => s._tasks);
            var developerId = sprintTasks?.Select(task => task.DeveloperId).Distinct().ToList();

            var developers = (await _developerRepository.GetDeveloperByIdAsync(developerId))
                .ToDictionary(dev => dev.Id, dev => dev);

            var result = sprintTasks?.Select(task => new GetAllTasksDto
            {
                Id = task.Id,
                TaskTitle = task.TaskTitle,
                TaskDescription = task.TaskDescription,
                TaskDuration = task.TaskDuration,
                SprintId = task.SprintId,
                SprintTitle = task.Sprint?.SprintTitle,
                UserName = developers.TryGetValue(task.DeveloperId, out var dev) ? dev.UserName : "Unknown"
            }).ToList();

            return result;

        }
    }
}
