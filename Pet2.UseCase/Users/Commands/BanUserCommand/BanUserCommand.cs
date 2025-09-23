using Pet2.Domain.Results;
using Pet2.UseCase.Abstractions.Messaging;
using Pet2.UseCase.Users.Reps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Users.Commands.BanUserCommand
{
    public class BanUserCommand : ICommand
    {
        public int Id { get; set; }
    }
    public class BanUserCommandHandler(IUserRep rep)
        : ICommandHandler<BanUserCommand>
    {
        public async Task<Result> Handle(BanUserCommand command, CancellationToken token = default)
        {
            var user = await rep.GetById(command.Id, token);
            if (user is null)
                return Result.Failure("User not exists!");
            if (!await rep.Delete(user, token))
                return Result.Failure("Invalid user delete!");
            if(rep.Save() == 0)
                return Result.Failure("Invalid user delete save!");
            return Result.Success();
        }
    }
}
