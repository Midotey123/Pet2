using Pet2.Domain.Models;
using Pet2.Domain.Results;
using Pet2.UseCase.Abstractions.Messaging;
using Pet2.UseCase.Auth;
using Pet2.UseCase.Users.Reps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Users.Commands
{
    public class RegisterUserCommand : ICommand
    {
        public string Email { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
    }
    public class RegisterUserCommandHandler(
        IUserRep rep,
        IPasswordHasher passwordHasher) 
        : ICommandHandler<RegisterUserCommand>
    {
        public async Task<Result> Handle(RegisterUserCommand command, CancellationToken token = default)
        {
            if (!await rep.IsUserUnique(command.Email, command.Username))
                return Result.Failure("User with that username/email is exists!");

            var hashedPassword = passwordHasher.Generate(command.PasswordHash);

            var createResult = User.Create(command.Email, command.Username, hashedPassword);
            if (!createResult.IsSuccess)
                return createResult;
            if (!await rep.Add(createResult.Value, token))
                return Result.Failure("Invalid user add!");
            if (rep.Save() == 0)
                return Result.Failure("Invalid user add!");
            return Result.Success();
        }
    }
}
