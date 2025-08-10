using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagment.Domain.Aggregates.DeveloperAggregate;
using TaskManagment.Domain.Aggregates.ProjectAggregate;

namespace TaskManagment.Application.Projects.Queries.TaskQueries.GetTaskById
{
    public class GetTaskByIdQueryHandler : IRequestHandler<GetTaskByIdQuery, GetTaskByIdDto>
    {
        private readonly IMapper _mapper;
        private readonly IProjectRepository _projectRepository;
        private readonly IDeveloperRepository _developerRepository;

        public GetTaskByIdQueryHandler(IProjectRepository projectRepository, IMapper mapper, IDeveloperRepository developerRepository)
        {
            _projectRepository = projectRepository;
            _mapper = mapper;
            _developerRepository = developerRepository;
        }

        public async Task<GetTaskByIdDto> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
        {
            var project = await _projectRepository.GetAllTasksByProjectIdAsync(request.ProjectId);

            var task = project.Sprints.SelectMany(p => p._tasks).FirstOrDefault(p => p.Id == request.TaskId);

            var data = _mapper.Map<GetTaskByIdDto>(task);

            if (task?.DeveloperId != null)
            {
                var developer = await _developerRepository.GetDeveloperByIdAsync(task.DeveloperId);
                data.UserName = developer?.UserName ?? "Unknown";
            }
            else
            {
                data.UserName = "Unknown";
            }

            return data;
        }
    }
}
