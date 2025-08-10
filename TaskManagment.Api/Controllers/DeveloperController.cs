using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskManagment.Application.Developers.Commands.CreateDeveloper;
using TaskManagment.Application.Developers.Commands.DeleteDeveloper;
using TaskManagment.Application.Developers.Commands.EditDeveloper;
using TaskManagment.Application.Developers.Commands.EditUserProfile;
using TaskManagment.Application.Developers.Commands.UserLogin;
using TaskManagment.Application.Developers.Queries.GetAllDevelopers;
using TaskManagment.Application.Developers.Queries.GetDeveloperById;
using TaskManagment.Domain.Aggregates.DeveloperAggregate;

namespace TaskManagment.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public partial class DeveloperController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DeveloperController( IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("CreateDeveloper")]
        public async Task<ActionResult> CreateDeveloper([FromBody] CreateDeveloperCommand developerValues)
        {
            var validator = new CreateDeveloperValidator();
            var validationResult = await validator.ValidateAsync(developerValues);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            await _mediator.Send(developerValues);
            return Ok();
        }


        [HttpPut("EditDeveloper")]
        public async Task<IActionResult> UpdateDeveloper(EditDeveloperCommand newDeveloperValues)
        {
            var validator = new EditUserValidator();
            var validationResult = await validator.ValidateAsync(newDeveloperValues);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            await _mediator.Send(newDeveloperValues);
            return Ok();
        }

        [HttpPut("EditDeveloperProfile")]
        public async Task<IActionResult> EditDeveloperProfile(EditUserProfileCommand newDeveloperValues)
        {

            await _mediator.Send(newDeveloperValues);
            return Ok();
        }


        [HttpDelete("Delete/{developerId}")]
        public async Task<IActionResult> DeleteDeveloper(int developerId)
        {
            var deleteDeveloper = new DeleteDeveloperCommand() { DeveloperId = developerId };
            await _mediator.Send(deleteDeveloper);
            return Ok();
        }

        [HttpGet("GetAllDevelopers")]
        public async Task<ActionResult<List<Developer>>> GetAllDevelopers()
        {
            var developers = await _mediator.Send(new GetAllDevelopersQuery());
            return Ok(developers);
        }

        [HttpGet("GetDeveloperById/{developerId}")]
        public async Task<ActionResult<List<Developer>>> GetDeveloperById(int developerId)
        {
            var developer = await _mediator.Send(new GetDeveloperByIdQuery { DeveloperId = developerId });
            return Ok(developer);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginCommand loginCommand)
        {
            var validator = new UserLoginValidator();
            var validationResult = await validator.ValidateAsync(loginCommand);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            } 

            var token = await _mediator.Send(loginCommand);

            if (token != null)
            {
                return Ok(token);
            }

            return Unauthorized();
        }
    }
}
