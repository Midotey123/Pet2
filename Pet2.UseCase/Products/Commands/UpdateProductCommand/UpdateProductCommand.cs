using Pet2.Domain.Results;
using Pet2.UseCase.Abstractions.Messaging;
using Pet2.UseCase.Products.Reps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Products.Commands.UpdateProductCommand
{
    public class UpdateProductCommand : ICommand
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Size { get; set; }
        public int Price { get; set; }
    }
    public class UpdateProductCommandHandler(IProductRep rep)
        : ICommandHandler<UpdateProductCommand>
    {
        public async Task<Result> Handle(UpdateProductCommand command, CancellationToken token = default)
        {
            var product = await rep.GetById(command.Id, token);
            if (product == null)
                return Result.Failure("Product not exists!");
            if (!await rep.IsProductUnique(command.Name, product.CompanyId, token))
                return Result.Failure("Product name is taken for that company!");
            var updateResult = product.Update(command.Name, command.Size, command.Price);
            if (!updateResult.IsSuccess)
                return updateResult;
            if (!await rep.Update(product, token))
                return Result.Failure("Invalid update!");
            if (rep.Save() == 0)
                return Result.Failure("Invalid save!");
            return Result.Success();
        }
    }


}
