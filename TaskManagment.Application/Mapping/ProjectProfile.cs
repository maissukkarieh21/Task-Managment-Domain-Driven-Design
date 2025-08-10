using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagment.Application.Projects.Commands.ProjectCommands.CreateProject;
using TaskManagment.Application.Projects.Commands.ProjectCommands.DeleteProject;
using TaskManagment.Application.Projects.Commands.ProjectCommands.EditProject;
using TaskManagment.Application.Projects.Queries.ProjectQueries.GetAllProjects;
using TaskManagment.Domain.Aggregates.ProjectAggregate;

namespace TaskManagment.Application.Mapping
{
    public class ProjectProfile : Profile
    {
        public ProjectProfile()
        {
            CreateMap<CreateProjectCommand, Project>();
            CreateMap<EditProjectCommand, Project>();
            CreateMap<DeleteProjectCommand, Project>();
            CreateMap<Project, GetAllProjectsQuery>().ReverseMap();
            CreateMap<Project, GetAllProjectsDto>();
        }
    }
}
