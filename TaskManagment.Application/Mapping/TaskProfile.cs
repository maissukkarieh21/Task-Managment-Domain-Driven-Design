using AutoMapper;
using TaskManagment.Application.Projects.Queries.TaskQueries.GetAllTasks;
using TaskManagment.Application.Projects.Queries.TaskQueries.GetDeveloperTasks;
using TaskManagment.Application.Projects.Queries.TaskQueries.GetTaskById;
using TaskManagment.Domain.Aggregates.ProjectAggregate;

namespace TaskManagment.Application.Mapping
{
    public class TaskProfile : Profile
    {
        public TaskProfile()
        {
            CreateMap<Tasks, GetAllTasksDto>()
                .ForMember(dest => dest.SprintTitle, opt => opt.MapFrom(src => src.Sprint.SprintTitle));

            CreateMap<Tasks , GetTaskByIdDto>()
                .ForMember(dest => dest.SprintTitle, opt => opt.MapFrom(src => src.Sprint.SprintTitle));

            CreateMap<Tasks, GetDeveloperTasksDto>()
                .ForMember(dest => dest.SprintTitle, opt => opt.MapFrom(src => src.Sprint.SprintTitle))
                .ForMember(dest => dest.ProjectName, opt => opt.MapFrom(src => src.Sprint._projects.ProjectName));
        }
    }
}
