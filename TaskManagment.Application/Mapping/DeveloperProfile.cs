using AutoMapper;
using TaskManagment.Application.Developers.Commands.CreateDeveloper;
using TaskManagment.Application.Developers.Commands.EditDeveloper;
using TaskManagment.Application.Developers.Commands.UserLogin;
using TaskManagment.Application.Developers.Queries.GetAllDevelopers;
using TaskManagment.Application.Developers.Queries.GetDeveloperById;
using TaskManagment.Domain.Aggregates.DeveloperAggregate;

namespace TaskManagment.Application.Mapping
{
    public class DeveloperProfile : Profile
    {
        public DeveloperProfile()
        {
            CreateMap<CreateDeveloperCommand, Developer>();
            CreateMap<EditDeveloperCommand, Developer>();
            CreateMap<LoginCommand, Developer>();
            CreateMap<Developer, GetDeveloperByIdDto>();
            CreateMap<Developer, GetAllDevelopersDto>();
        }
    }
}
