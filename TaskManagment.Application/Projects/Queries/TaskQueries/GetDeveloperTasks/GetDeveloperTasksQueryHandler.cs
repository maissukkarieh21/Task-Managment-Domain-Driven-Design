using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using TaskManagment.Domain.Aggregates.DeveloperAggregate;
using TaskManagment.Domain.Aggregates.ProjectAggregate;

namespace TaskManagment.Application.Projects.Queries.TaskQueries.GetDeveloperTasks
{
    public class GetDeveloperTasksQueryHandler : IRequestHandler<GetDeveloperTasksQuery,List<GetDeveloperTasksDto>>
    {
        private readonly IMapper _mapper;
        private readonly IProjectRepository _projectRepository;
        private readonly ILogger<GetDeveloperTasksQuery> _logger;
        private readonly IDeveloperRepository _developerRepository;

        public GetDeveloperTasksQueryHandler(IProjectRepository projectRepository, IMapper mapper, ILogger<GetDeveloperTasksQuery> logger, IDeveloperRepository developerRepository)
        {
            _projectRepository = projectRepository;
            _mapper = mapper;
            _logger = logger;
            _developerRepository = developerRepository;
        }
        public async Task<List<GetDeveloperTasksDto>> Handle(GetDeveloperTasksQuery request, CancellationToken cancellationToken)
        {
            var developerTasks = await _projectRepository.GetAllTasksByProjectIdAsync(request.ProjectId);

            var task = developerTasks?.Sprints?.SelectMany(s =>s._tasks).Where(t=>t.DeveloperId == request.DeveloperId);

            var result = _mapper.Map<List<GetDeveloperTasksDto>>(task);

            return result;
        }
    }
}
