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

namespace Pet2.UseCase.Users.Commands.LoginUserCommand
{
    public class LoginUserCommand : ICommand<string>
    {
        public string? Email { get; set; }
        public string? Username { get; set; }
        public string Password { get; set; }
    }
    public class LoginUserCommandHandler(
        IUserRep rep,
        IPasswordHasher hasher,
        IJwtProvider jwtProvider)
        : ICommandHandler<LoginUserCommand, string>
    {
        public async Task<Result<string>> Handle(LoginUserCommand command, CancellationToken token = default)
        {
            if (command.Username is null && command.Email is null)
                return Result<string>.Failure("Nothing entered. Username/Email date should be!");
            if (command.Username != null && command.Email != null)
                return Result<string>.Failure("Enter something one - Username or Email!");
            User user = null;
            if (command.Username != null)
                user = await rep.GetByUsername(command.Username, token);
            if (command.Email != null)
                user = await rep.GetByEmail(command.Email, token);
            if (user == null)
                return Result<string>.Failure("User with that email/username not exists!");

            if (!hasher.Verify(command.Password, user.PasswordHash))
                return Result<string>.Failure("Invalid password!");
            var jwtToken = jwtProvider.GenerateToken(user);

            return Result<string>.Success(jwtToken);
        }
    }
}
