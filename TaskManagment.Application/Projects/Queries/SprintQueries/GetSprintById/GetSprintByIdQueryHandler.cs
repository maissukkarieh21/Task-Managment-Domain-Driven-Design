using AutoMapper;
using MediatR;
using TaskManagment.Domain.Aggregates.ProjectAggregate;

namespace TaskManagment.Application.Projects.Queries.SprintQueries.GetSprintById
{
    public class GetSprintByIdQueryHandler : IRequestHandler<GetSprintByIdQuery, GetSprintByIdDto>
    {
        private readonly IMapper _mapper;
        private readonly IProjectRepository _projectRepository;

        public GetSprintByIdQueryHandler(IProjectRepository projectRepository, IMapper mapper)
        {
            _projectRepository = projectRepository;
            _mapper = mapper;
        }

        public async Task<GetSprintByIdDto> Handle(GetSprintByIdQuery request, CancellationToken cancellationToken)
        {
            var projectById = await _projectRepository.GetAllSprintsByProjectIdAsync(request.ProjectId);

            var sprint = projectById?.Sprints?.FirstOrDefault(s => s.Id == request.SprintId);
            var data = _mapper.Map<GetSprintByIdDto>(sprint);

            return data;

        }
    }
}
