using Microsoft.AspNetCore.Mvc;
using Pet2.UseCase.Abstractions.Messaging;
using Pet2.UseCase.Companies.Commands;
using Pet2.UseCase.Orders.Commands.CreateOrderCommand;
using Pet2.UseCase.Orders.Commands.DeleteOrderCommand;
using Pet2.UseCase.Users.Commands.BanUserCommand;

namespace Pet2.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateOrderCommand command,
            [FromServices] ICommandHandler<CreateOrderCommand> handler,
            CancellationToken token)
        {
            var createResult = await handler.Handle(command, token);
            if (!createResult.IsSuccess)
                return BadRequest(createResult.Error);
            return Created();
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(
            [FromBody] DeleteOrderCommand command,
            [FromServices] ICommandHandler<DeleteOrderCommand> handler,
            CancellationToken token)
        {
            var deleteResult = await handler.Handle(command, token);
            if (!deleteResult.IsSuccess)
                return BadRequest(deleteResult.Error);
            return NoContent();
        }
    }
}
