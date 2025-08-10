using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagment.Domain.Aggregates.ProjectAggregate;

namespace TaskManagment.Application.Projects.Queries.SprintQueries.GetAllSprints
{
    public class GetAllSprintsQueryHandler : IRequestHandler<GetAllSprintsQuery, List<GetAllSprintsDto>>
    {

        private readonly IMapper _mapper;
        private readonly IProjectRepository _projectRepository;
        private readonly ILogger<GetAllSprintsQueryHandler> _logger;

        public GetAllSprintsQueryHandler(IProjectRepository projectRepository, IMapper mapper, ILogger<GetAllSprintsQueryHandler> logger)
        {
            _projectRepository = projectRepository;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<List<GetAllSprintsDto>> Handle(GetAllSprintsQuery request, CancellationToken cancellationToken)
        {

                try
                {
                    var project = await _projectRepository.GetAllSprintsByProjectIdAsync(request.ProjectId);

                    if (project == null)
                    {
                        _logger.LogError($"Project with ID {request.ProjectId} not found.");
                        return null;
                    }

                    var sprints = project.Sprints;

                    var data = _mapper.Map<List<GetAllSprintsDto>>(sprints);

                    return data;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while handling GetAllSprintstQuery");
                    throw;
                }
            }
        }
    }

