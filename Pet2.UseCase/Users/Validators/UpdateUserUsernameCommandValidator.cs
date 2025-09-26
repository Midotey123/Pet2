using FluentValidation;
using Pet2.UseCase.Users.Commands.UpdateUserUsernameCommand;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Users.Validators
{
    public class UpdateUserUsernameCommandValidator : AbstractValidator<UpdateUserUsernameCommand>
    {
        public UpdateUserUsernameCommandValidator()
        {
            //RuleFor(c => c.Id)
            //    .GreaterThan(0).WithMessage("Id is less than 1!");
            RuleFor(c => c.Username)
                    .NotNull().WithMessage("Username is null!")
                    .NotEmpty().WithMessage("Username is empty!");
        }
    }
}
