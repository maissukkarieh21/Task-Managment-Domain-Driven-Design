using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskManagment.Application.Projects.Commands.ProjectCommands.DeleteProject;
using TaskManagment.Application.Projects.Queries.ProjectQueries.GetAllProjects;
using TaskManagment.Application.Projects.Queries.ProjectQueries.GetProjectById;
using TaskManagment.Application.Projects.Commands.ProjectCommands.CreateProject;
using TaskManagment.Application.Projects.Commands.ProjectCommands.EditProject;
using TaskManagment.Domain.Aggregates.ProjectAggregate;
using Microsoft.AspNetCore.Authorization;
using TaskManagment.Application.Developers.Commands.CreateDeveloper;
using FluentValidation;

namespace TaskManagment.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public partial class ProjectController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProjectController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Policy = "admin")]
        [HttpPost("CreateProject")]
        public async Task<ActionResult> CreateProject([FromBody] CreateProjectCommand projectValues)
        {
            var validator = new CreateProjectValidator();
            var validationResult = await validator.ValidateAsync(projectValues);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            await _mediator.Send(projectValues);
            return Ok();

        }

        [Authorize(Policy = "admin")]
        [HttpPut("EditProject")]
        public async Task<IActionResult> UpdateProject(EditProjectCommand newProjectValues)
        {
            var validator = new EditProjectValidator();
            var validationResult = await validator.ValidateAsync(newProjectValues);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            await _mediator.Send(newProjectValues);
            return Ok();
        }

        [Authorize(Policy = "admin")]
        [HttpDelete("Delete/{projectId}")]
        public async Task<IActionResult> DeleteProject(int projectId)
        {
            var deleteProject = new DeleteProjectCommand() { Id = projectId };
            await _mediator.Send(deleteProject);
            return Ok();
        }


        [HttpGet("GetAllProjects")]
        public async Task<ActionResult<List<Project>>> GetAllProjects()
        {
            var projects = await _mediator.Send(new GetAllProjectsQuery());
            return Ok(projects);
        }

        [HttpGet("GetProjectById/{projectId}")]
        public async Task<ActionResult<List<Project>>> GetProjectById(int projectId)
        {
            var project = await _mediator.Send(new GetProjectByIdQuery { ProjectId = projectId });
            return Ok(project);
        }
    }
}
