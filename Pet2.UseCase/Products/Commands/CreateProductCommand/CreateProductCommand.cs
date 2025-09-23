using Pet2.Domain.Models;
using Pet2.Domain.Results;
using Pet2.UseCase.Abstractions.Messaging;
using Pet2.UseCase.Companies.Reps;
using Pet2.UseCase.Products.Reps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Products.Commands.CreateProductCommand
{
    public class CreateProductCommand : ICommand
    {
        public string Name { get; set; }
        public int Size { get; set; }
        public int Price { get; set; }
        public int CompanyId { get; set; }
    }
    public class CreateProductCommandHandler(
        IProductRep rep,
        ICompanyRep companyRep) 
        : ICommandHandler<CreateProductCommand>
    {
        public async Task<Result> Handle(CreateProductCommand command, CancellationToken token = default)
        {
            var company = await companyRep.GetById(command.CompanyId, token);
            if(company == null)
                return Result.Failure("Company not exists!");
            if (!await rep.IsProductUnique(command.Name, command.CompanyId, token))
                return Result.Failure("Product with that name in that company already exists!");
            var createResult = Product.Create(command.Name, command.Size, command.Price, company);
            if (!createResult.IsSuccess)
                return createResult;
            if (!await rep.Add(createResult.Value))
                return Result.Failure("Invalid product add!");
            if(rep.Save() == 0)
                return Result.Failure("Invalid product add!");
            return Result.Success();
        }
    }
}
