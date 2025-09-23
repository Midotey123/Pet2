using Pet2.Domain.Results;
using Pet2.UseCase.Abstractions.Messaging;
using Pet2.UseCase.Products.Reps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Products.Commands.DeleteProductCommand
{
    public class DeleteProductCommand : ICommand
    {
        public int Id { get; set; }
    }
    public class DeleteProductCommandHandler(IProductRep rep)
        : ICommandHandler<DeleteProductCommand>
    {
        public async Task<Result> Handle(DeleteProductCommand command, CancellationToken token = default)
        {
            var product = await rep.GetById(command.Id, token);
            if (product == null)
                return Result.Failure("Product not exists!");
            if (!await rep.Delete(product, token))
                return Result.Failure("Invalid delete!");
            if (rep.Save() == 0)
                return Result.Failure("Invalid save!");
            return Result.Success();
        }
    }
}
