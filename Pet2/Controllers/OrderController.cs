using Microsoft.AspNetCore.Mvc;
using Pet2.Domain.Enums.Auth;
using Pet2.Infrastructure.Services.Auth;
using Pet2.UseCase.Abstractions.Messaging;
using Pet2.UseCase.Companies.Commands;
using Pet2.UseCase.Orders.Commands.CreateOrderCommand;
using Pet2.UseCase.Orders.Commands.DeleteOrderCommand;
using Pet2.UseCase.Orders.DTOs;
using Pet2.UseCase.Orders.Queries;
using Pet2.UseCase.Users.Commands.BanUserCommand;

namespace Pet2.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [HasPermission(PermissionEnum.UserPermission)]
    public class OrderController : ControllerBase
    {
        [HttpGet("GetByUserId/{id}")]
        public async Task<IActionResult> GetByUserId(
            int id,
            [FromServices]IQueryHandler<GetAllOrdersByUserQuery, List<OrderResponse>> handler,
            CancellationToken token)
        {
            var queryResult = await handler.Handle(new GetAllOrdersByUserQuery(id), token);
            if (!queryResult.IsSuccess)
                return BadRequest(queryResult.Error);
            return Ok(queryResult.Value);
        }
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(
            int id,
            [FromServices]IQueryHandler<GetOrderInfoByUserQuery, OrderInfoResponse> handler,
            CancellationToken token)
        {
            var queryResult = await handler.Handle(new GetOrderInfoByUserQuery(id), token);
            if (!queryResult.IsSuccess)
                return BadRequest(queryResult.Error);
            return Ok(queryResult.Value);
        }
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
