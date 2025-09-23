using Microsoft.AspNetCore.Mvc;
using Pet2.UseCase.Abstractions.Messaging;
using Pet2.UseCase.Companies.Commands;
using Pet2.UseCase.Products.Commands;

namespace Pet2.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        [HttpPost("Company")]
        public async Task<IActionResult> CreateCompany(
            [FromBody]CreateCompanyCommand command,
            [FromServices]ICommandHandler<CreateCompanyCommand> handler,
            CancellationToken token)
        {
            var createResult = await handler.Handle(command, token);
            if (!createResult.IsSuccess)
                return BadRequest(createResult.Error);
            return Created();
        }
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody]CreateProductCommand command,
            [FromServices]ICommandHandler<CreateProductCommand> handler,
            CancellationToken token)
        {
            var createResult = await handler.Handle(command, token);
            if (!createResult.IsSuccess)
                return BadRequest(createResult.Error);
            return Created();
        }

    }
}
