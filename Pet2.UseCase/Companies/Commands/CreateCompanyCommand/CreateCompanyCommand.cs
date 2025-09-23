using Pet2.Domain.Models;
using Pet2.Domain.Results;
using Pet2.UseCase.Abstractions.Messaging;
using Pet2.UseCase.Companies.Reps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Companies.Commands.CreateCompanyCommand
{
    public class CreateCompanyCommand : ICommand
    {
        public string Title { get; set; }
    }
    public class CreateCompanyCommandHandler(ICompanyRep rep)
        : ICommandHandler<CreateCompanyCommand>
    {
        public async Task<Result> Handle(CreateCompanyCommand command, CancellationToken token = default)
        {
            if (!await rep.IsTitleUnique(command.Title))
                return Result.Failure("Title is taken!");
            var createResult = Company.Create(command.Title);
            if (!createResult.IsSuccess)
                return createResult;
            if (!await rep.Add(createResult.Value, token))
                return Result.Failure("Invalid company add!");
            if(rep.Save() == 0)
                return Result.Failure("Invalid company add!");
            return Result.Success();
        }
    }

}
