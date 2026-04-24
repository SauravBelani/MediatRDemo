using MediatR;
using MediatRDemo.Features.Users.Commands.CreateUser;
using MediatRDemo.Features.Users.Queries.GetUser;
using Microsoft.AspNetCore.Mvc;

namespace MediatRDemo.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create(string name)
        {
            var id = await _mediator.Send(new CreateUserCommand { Name = name });
            return Ok(id);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var user = await _mediator.Send(new GetUserQuery { Id = id });
            return Ok(user);
        }
    }
}
