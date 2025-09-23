using FluentValidation;
using Pet2.UseCase.Users.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Users.Validators
{
    public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserCommandValidator()
        {
            RuleFor(c => c.Email)
                .NotNull().WithMessage("Email is null!")
                .NotEmpty().WithMessage("Email is empty!")
                .EmailAddress().WithMessage("Invalid email format!");
            RuleFor(c => c.Username)
                .NotNull().WithMessage("Username is null!")
                .NotEmpty().WithMessage("Username is empty!");
            RuleFor(c => c.PasswordHash)
                .NotNull().WithMessage("PasswordHash is null!")
                .NotEmpty().WithMessage("PasswordHash is empty!");
        }
    }
}
