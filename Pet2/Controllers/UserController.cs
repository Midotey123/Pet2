using Microsoft.AspNetCore.Mvc;
using Pet2.UseCase.Abstractions.Messaging;
using Pet2.UseCase.Users.Commands;
using Pet2.UseCase.Users.Commands.UpdateUserUsernameCommand;

namespace Pet2.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        [HttpGet("TEST")]
        public async Task<IActionResult> Test()
        {
            throw new Exception("NIGGER");
            return Ok();
        }
        [HttpPost]
        public async Task<IActionResult> Register(
            [FromBody]RegisterUserCommand command,
            [FromServices]ICommandHandler<RegisterUserCommand> handler,
            CancellationToken token)
        {
            var registerResult = await handler.Handle(command, token);
            if (!registerResult.IsSuccess)
                return BadRequest(registerResult.Error);
            return Created();
        }
        [HttpPut("Username")]
        public async Task<IActionResult> UpdateUsername(
            [FromBody]UpdateUserUsernameCommand command,
            [FromServices]ICommandHandler<UpdateUserUsernameCommand> handler,
            CancellationToken token)
        {
            var registerResult = await handler.Handle(command, token);
            if (!registerResult.IsSuccess)
                return BadRequest(registerResult.Error);
            return NoContent();
        }
        
    } 
}
