using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskManagment.Application.Projects.Commands.SprintCommands.DeleteSprint;
using TaskManagment.Application.Projects.Queries.SprintQueries.GetSprintById;
using TaskManagment.Application.Projects.Commands.SprintCommands.CreateSprint;
using TaskManagment.Application.Projects.Commands.SprintCommands.EditSprint;
using TaskManagment.Application.Projects.Queries.SprintQueries.GetAllSprints;
using TaskManagment.Domain.Aggregates.ProjectAggregate;
using Microsoft.AspNetCore.Authorization;

namespace TaskManagment.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public partial class SprintController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SprintController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Policy = "admin")]
        [HttpPost("CreateSprint")]
        public async Task<ActionResult> CreateSprint([FromBody] CreateSprintCommand sprintValues)
        {
            var validator = new CreateSprintValidator();
            var validationResult = await validator.ValidateAsync(sprintValues);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            await _mediator.Send(sprintValues);
            return Ok();

        }

        [Authorize(Policy = "admin")]
        [HttpPut("EditSprint")]
        public async Task<IActionResult> UpdateSprint(EditSprintCommand newSprintValues)
        {
            var validator = new EditSprintValidator();
            var validationResult = await validator.ValidateAsync(newSprintValues);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            await _mediator.Send(newSprintValues);
            return Ok();
        }

        [Authorize(Policy = "admin")]
        [HttpDelete("Delete/{sprintId}/{projectId}")]
        public async Task<IActionResult> DeleteSprint(int sprintId , int projectId)
        {
            var deleteSprint = new DeleteSprintCommand() { SprintId = sprintId , ProjectId = projectId };
            await _mediator.Send(deleteSprint);
            return Ok();
        }


        [HttpGet("{projectId}/GetAllSprints")]
        public async Task<IActionResult> GetAllSprints(int projectId)
        {
            var query = new GetAllSprintsQuery { ProjectId = projectId };
            var result = await _mediator.Send(query);

            if (result == null)
            {
                return NotFound($"Project with ID {projectId} not found.");
            }

            return Ok(result);
        }

        [HttpGet("GetSprintById/{sprintId}/{projectId}")]
        public async Task<ActionResult<List<Sprint>>> GetSprintById(int sprintId,int projectId)
        {
            var sprint = await _mediator.Send(new GetSprintByIdQuery { SprintId = sprintId , ProjectId = projectId });
            return Ok(sprint);
        }
    }
}
