using Azure.Core;
using CQRS.Application.Features.Users.Commands;
using CQRS.Application.Features.Users.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CQRS.api.Controllers
{
    [Controller]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateUserRequest createUser)
        {
            var response = await _mediator.Send(new CreateUserCommand(createUser));
            return Ok(response);
        }

        [HttpGet("GetUserById/{id}")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            var response = await _mediator.Send(new GetUserByIdQuery(id));
            return Ok(response);
        }
        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] UpdateUserRequest createUser)
        {
            var response = await _mediator.Send(new UpdateUserCommand(createUser));
            if(response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }
    }
}
