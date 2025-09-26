using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pet2.Domain.Enums.Auth;
using Pet2.Infrastructure.Services.Auth;
using Pet2.UseCase.Abstractions.Messaging;
using Pet2.UseCase.Users.Commands;
using Pet2.UseCase.Users.Commands.BanUserCommand;
using Pet2.UseCase.Users.Commands.LoginUserCommand;
using Pet2.UseCase.Users.Commands.UpdateUserUsernameCommand;

namespace Pet2.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        [HasPermission(PermissionEnum.TestPermission)]
        [HttpGet("TEST")]
        public async Task<IActionResult> Test()
        {
            //throw new Exception("NIGGER");
            return Ok();
        }
        [HttpPost("Register")]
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
        [HttpPost("Login")]
        public async Task<IActionResult> Login(
            [FromBody]LoginUserCommand command,
            [FromServices]ICommandHandler<LoginUserCommand, string> handler,
            CancellationToken token)
        {
            var loginResult = await handler.Handle(command, token);
            if (!loginResult.IsSuccess)
                return BadRequest(loginResult.Error);
            HttpContext.Response.Cookies.Append("tasty-cookies", loginResult.Value);
            return Ok();
        }
        [HasPermission(PermissionEnum.UserPermission)]
        [HttpPut("Username")]
        public async Task<IActionResult> UpdateUsername(
            [FromBody]UpdateUserUsernameCommand command,
            [FromServices]ICommandHandler<UpdateUserUsernameCommand> handler,
            CancellationToken token)
        {
            var updateResult = await handler.Handle(command, token);
            if (!updateResult.IsSuccess)
                return BadRequest(updateResult.Error);
            return NoContent();
        }
        [HasPermission(PermissionEnum.AdminPermission)]
        [HttpDelete("Ban")]
        public async Task<IActionResult> Ban(
            [FromBody]BanUserCommand command,
            [FromServices]ICommandHandler<BanUserCommand> handler,
            CancellationToken token)
        {
            var banResult = await handler.Handle(command, token);
            if (!banResult.IsSuccess)
                return BadRequest(banResult.Error);
            return NoContent();
        }
        
    } 
}
