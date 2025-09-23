using Microsoft.AspNetCore.Mvc;
using Pet2.UseCase.Abstractions.Messaging;
using Pet2.UseCase.Companies.Commands;
using Pet2.UseCase.Orders.Commands;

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
    }
}
