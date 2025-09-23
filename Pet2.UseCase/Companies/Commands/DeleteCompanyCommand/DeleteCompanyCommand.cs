using FluentValidation;
using Pet2.Domain.Results;
using Pet2.UseCase.Abstractions.Messaging;
using Pet2.UseCase.Companies.Reps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Companies.Commands.DeleteCompanyCommand
{
    public class DeleteCompanyCommand : ICommand
    {
        public int Id { get; set; }
    }
    public class DeleteCompanyCommandHandler(ICompanyRep rep)
        : ICommandHandler<DeleteCompanyCommand>
    {
        public async Task<Result> Handle(DeleteCompanyCommand command, CancellationToken token = default)
        {
            var company = await rep.GetById(command.Id, token);
            if (company == null)
                return Result.Failure("Company not exists!");
            if (!await rep.Delete(company, token))
                return Result.Failure("Invalid delete!");
            if (rep.Save() == 0)
                return Result.Failure("Invalid save!");
            return Result.Success();
        }
    }
}
