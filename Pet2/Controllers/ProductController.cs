using Microsoft.AspNetCore.Mvc;
using Pet2.Domain.Enums.Auth;
using Pet2.Infrastructure.Services.Auth;
using Pet2.UseCase.Abstractions.Messaging;
using Pet2.UseCase.Companies.Commands.CreateCompanyCommand;
using Pet2.UseCase.Companies.Commands.DeleteCompanyCommand;
using Pet2.UseCase.Orders.Commands.DeleteOrderCommand;
using Pet2.UseCase.Products.Commands.CreateProductCommand;
using Pet2.UseCase.Products.Commands.DeleteProductCommand;
using Pet2.UseCase.Products.Commands.UpdateProductCommand;
using Pet2.UseCase.Products.DTOs;
using Pet2.UseCase.Products.Queries.GetAllProductsQuery;
using Pet2.UseCase.Products.Queries.GetByFilterQuery;
using Pet2.UseCase.Products.Queries.GetByNameQuery;
using Pet2.UseCase.Products.Queries.GetProductByIdQuery;
using Pet2.UseCase.Users.Commands.UpdateUserUsernameCommand;

namespace Pet2.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        [HttpGet("All/{pageNum}/{pageSize}")]
        public async Task<IActionResult> GetAll(
            int pageNum,
            int pageSize,
            [FromServices] IQueryHandler<GetAllProductsQuery, List<ProductResponse>> handler,
            CancellationToken token)
        {
            var result = await handler.Handle(new GetAllProductsQuery(pageNum, pageSize), token);
            if (!result.IsSuccess)
                return BadRequest(result.Error);
            return Ok(result.Value);
        }
        [HttpGet("ById/{id}")]
        public async Task<IActionResult> GetById(
            int id,
            [FromServices] IQueryHandler<GetProductByIdQuery, ProductInfoResponse> handler,
            CancellationToken token)
        {
            var result = await handler.Handle(new GetProductByIdQuery(id), token);
            if (!result.IsSuccess)
                return BadRequest(result.Error);
            return Ok(result.Value);
        }
        [HttpGet("Filters/{pageNum}/{pageSize}")]
        public async Task<IActionResult> GetByFilters(
            int pageNum,
            int pageSize,
            [FromQuery] int? size, [FromQuery] int? minPrice, [FromQuery] int? maxPrice, [FromQuery] int? companyId,
            [FromServices] IQueryHandler<GetByFiltersQuery, List<ProductResponse>> handler,
            CancellationToken token)
        {
            var result = await handler.Handle(new GetByFiltersQuery(
                pageNum, pageSize, size, minPrice, maxPrice, companyId), token);
            if (!result.IsSuccess)
                return BadRequest(result.Error);
            return Ok(result.Value);
        }
        [HttpGet("ByName")]
        public async Task<IActionResult> GetByName(
            [FromQuery]string name,
            [FromServices] IQueryHandler<GetByNameQuery, List<ProductResponse>> handler,
            CancellationToken token)
        {
            var result = await handler.Handle(new GetByNameQuery(name), token);
            if (!result.IsSuccess)
                return BadRequest(result.Error);
            return Ok(result.Value);
        }
        [HasPermission(PermissionEnum.AdminPermission)]
        [HttpPost("Company")]
        public async Task<IActionResult> CreateCompany(
            [FromBody] CreateCompanyCommand command,
            [FromServices] ICommandHandler<CreateCompanyCommand> handler,
            CancellationToken token)
        {
            var createResult = await handler.Handle(command, token);
            if (!createResult.IsSuccess)
                return BadRequest(createResult.Error);
            return Created();
        }
        [HasPermission(PermissionEnum.AdminPermission)]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateProductCommand command,
            [FromServices] ICommandHandler<CreateProductCommand> handler,
            CancellationToken token)
        {
            var createResult = await handler.Handle(command, token);
            if (!createResult.IsSuccess)
                return BadRequest(createResult.Error);
            return Created();
        }
        [HasPermission(PermissionEnum.AdminPermission)]
        [HttpPut]
        public async Task<IActionResult> Update(
            [FromBody] UpdateProductCommand command,
            [FromServices] ICommandHandler<UpdateProductCommand> handler,
            CancellationToken token)
        {
            var updateResult = await handler.Handle(command, token);
            if (!updateResult.IsSuccess)
                return BadRequest(updateResult.Error);
            return NoContent();
        }
        [HasPermission(PermissionEnum.AdminPermission)]
        [HttpDelete("Company")]
        public async Task<IActionResult> DeleteCompany(
            [FromBody] DeleteCompanyCommand command,
            [FromServices] ICommandHandler<DeleteCompanyCommand> handler,
            CancellationToken token)
        {
            var deleteResult = await handler.Handle(command, token);
            if (!deleteResult.IsSuccess)
                return BadRequest(deleteResult.Error);
            return NoContent();
        }
        [HasPermission(PermissionEnum.AdminPermission)]
        [HttpDelete]
        public async Task<IActionResult> Delete(
            [FromBody] DeleteProductCommand command,
            [FromServices] ICommandHandler<DeleteProductCommand> handler,
            CancellationToken token)
        {
            var deleteResult = await handler.Handle(command, token);
            if (!deleteResult.IsSuccess)
                return BadRequest(deleteResult.Error);
            return NoContent();
        }

    }
}
