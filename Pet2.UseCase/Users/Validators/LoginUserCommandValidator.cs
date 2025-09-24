using FluentValidation;
using Pet2.UseCase.Users.Commands.LoginUserCommand;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Users.Validators
{
    public class LoginUserCommandValidator : AbstractValidator<LoginUserCommand>
    {
        public LoginUserCommandValidator()
        {
            RuleFor(c => c.Email)
                .Must(e =>
                {
                    if (e is null)
                        return true;
                    if (string.IsNullOrWhiteSpace(e))
                        return false;
                    return true;
                }).WithMessage("Email is empty!")
                .EmailAddress().WithMessage("Invalid email format!");
            RuleFor(c => c.Username)
                .Must(u =>
                {
                    if (u is null)
                        return true;
                    if (string.IsNullOrWhiteSpace(u))
                        return false;
                    return true;
                }).WithMessage("Username is empty!");
            RuleFor(c => c.Password)
                .NotNull().WithMessage("Password is null!")
                .NotEmpty().WithMessage("Password is empty!");
        }
    }
}
