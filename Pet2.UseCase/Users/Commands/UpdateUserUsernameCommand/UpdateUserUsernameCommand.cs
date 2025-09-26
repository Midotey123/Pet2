using Pet2.Domain.Results;
using Pet2.UseCase.Abstractions.Messaging;
using Pet2.UseCase.Auth;
using Pet2.UseCase.Users.Reps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Users.Commands.UpdateUserUsernameCommand
{
    public class UpdateUserUsernameCommand : ICommand
    {
        public string Username { get; set; }
    }
    public class UpdateUserUsernameCommandHandler(
        IUserRep rep,
        IUserContext userContext)
        : ICommandHandler<UpdateUserUsernameCommand>
    {
        public async Task<Result> Handle(UpdateUserUsernameCommand command, CancellationToken token = default)
        {
            var user = await rep.GetById(userContext.UserId, token);
            if (user == null)
                return Result.Failure("User not exists!");
            if (!await rep.IsUsernameUnique(command.Username))
                return Result.Failure("Username is taken");
            var updateResult = user.UpdateUsername(command.Username);
            if (!updateResult.IsSuccess)
                return updateResult;
            if (!await rep.Update(user, token))
                return Result.Failure("Invalid user's username update!");
            if (rep.Save() == 0)
                return Result.Failure("Invalid user's username update save!");
            return Result.Success();
        }
    }
}
