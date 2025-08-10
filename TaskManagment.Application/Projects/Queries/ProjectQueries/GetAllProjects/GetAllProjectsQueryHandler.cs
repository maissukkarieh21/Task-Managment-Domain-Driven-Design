using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagment.Domain.Aggregates.ProjectAggregate;

namespace TaskManagment.Application.Projects.Queries.ProjectQueries.GetAllProjects
{
    public class GetAllProjectsQueryHandler : IRequestHandler<GetAllProjectsQuery, List<GetAllProjectsDto>>
    {
        private readonly IMapper _mapper;
        private readonly IProjectRepository _projectRepository;
        private readonly ILogger<GetAllProjectsQueryHandler> _logger;

        public GetAllProjectsQueryHandler(IProjectRepository projectRepository, IMapper mapper, ILogger<GetAllProjectsQueryHandler> logger)
        {
            _projectRepository = projectRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<GetAllProjectsDto>> Handle(GetAllProjectsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var projects = await _projectRepository.GetAlProjectsAsync();

                var data = _mapper.Map<List<GetAllProjectsDto>>(projects);

                return data;
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "An error occurred while getting all projects");
                throw;
            }
        }
    }
}
