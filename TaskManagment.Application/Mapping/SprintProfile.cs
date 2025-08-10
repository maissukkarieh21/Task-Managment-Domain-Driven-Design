using AutoMapper;
using TaskManagment.Application.Projects.Queries.SprintQueries.GetAllSprints;
using TaskManagment.Application.Projects.Queries.SprintQueries.GetSprintById;
using TaskManagment.Domain.Aggregates.ProjectAggregate;

namespace TaskManagment.Application.Mapping
{
    public class SprintProfile :Profile
    {
        public SprintProfile()
        {
            CreateMap<Sprint, GetAllSprintsDto>()
                .ForMember(dest => dest.ProjectName, opt => opt.MapFrom(src => src._projects.ProjectName));

            CreateMap<Sprint, GetSprintByIdDto>()
                .ForMember(dest => dest.ProjectName, opt => opt.MapFrom(src => src._projects.ProjectName));
        }
    
    }
}
