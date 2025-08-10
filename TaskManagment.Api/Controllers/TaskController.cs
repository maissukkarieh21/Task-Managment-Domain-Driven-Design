using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskManagment.Application.Projects.Commands.TaskCommands.DeleteTask;
using TaskManagment.Application.Projects.Queries.TaskQueries.GetTaskById;
using TaskManagment.Application.Projects.Commands.TaskCommands.CreateTask;
using TaskManagment.Application.Projects.Commands.TaskCommands.EditTask;
using TaskManagment.Application.Projects.Queries.TaskQueries.GetAllTasks;
using Microsoft.AspNetCore.Authorization;
using TaskManagment.Application.Projects.Queries.TaskQueries.GetDeveloperTasks;
using TaskManagment.Application.Projects.Commands.SprintCommands.EditSprint;
using FluentValidation;

namespace TaskManagment.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public partial class TaskController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TaskController(IMediator mediator) 
        {
            _mediator = mediator;
        }

        [Authorize(Policy = "admin")]
        [HttpPost("CreateTask")]
        public async Task<ActionResult> CreateTask([FromBody] CreateTaskCommand taskValues)
        {
            var validator = new CreateTaskValidator();
            var validationResult = await validator.ValidateAsync(taskValues);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            await _mediator.Send(taskValues);
            if (taskValues != null)
            {
                return Ok();
            }
            return BadRequest();
        }

        [Authorize(Policy = "admin")]
        [HttpPut("EditTask")]
        public async Task<IActionResult> UpdateTask(EditTaskCommand newTaskValues)
        {
            var validator = new EditTaskValidator();
            var validationResult = await validator.ValidateAsync(newTaskValues);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            await _mediator.Send(newTaskValues);
            if (newTaskValues != null)
            {
                return Ok();
            }
            return BadRequest();
            
        }

        [Authorize(Policy = "admin")]
        [HttpDelete("Delete/{taskId}/{projectId}/{sprintId}")]
        public async Task<IActionResult> DeleteTask(int taskId, int projectId , int sprintId)
        {
            var deleteTask = new DeleteTaskCommand() { TaskId = taskId, ProjectId = projectId ,SprintId = sprintId };
            await _mediator.Send(deleteTask);
            return Ok();
        }


        [HttpGet("{projectId}/GetAllTasks")]
        public async Task<ActionResult<List<GetAllTasksDto>>> GetAllTasks(int projectId)
        {
            var sprintTasks = await _mediator.Send(new GetAllTasksQuery { ProjectId = projectId });
            return Ok(sprintTasks);
        }

        [HttpGet("GetTaskById/{taskId}/{projectId}")]
        public async Task<ActionResult<List<GetAllTasksDto>>> GetTaskById(int taskId , int projectId)
        {
            var task = await _mediator.Send(new GetTaskByIdQuery { TaskId = taskId , ProjectId = projectId });
            return Ok(task);
        }

        [HttpGet("GetDeveloperTasks/{projectId}/{developerId}")]
        public async Task<ActionResult<List<GetDeveloperTasksDto>>> GetDeveloperTasks( int projectId,int developerId)
        {
            var developoerTasks = await _mediator.Send(new GetDeveloperTasksQuery { ProjectId = projectId ,DeveloperId = developerId });
            return Ok(developoerTasks);
        }
    }
}
