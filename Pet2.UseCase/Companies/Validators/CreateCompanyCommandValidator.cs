using FluentValidation;
using Pet2.UseCase.Companies.Commands.CreateCompanyCommand;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Companies.Validators
{
    public class CreateCompanyCommandValidator : AbstractValidator<CreateCompanyCommand>
    {
        public CreateCompanyCommandValidator()
        {
            RuleFor(c => c.Title)
                .NotNull().WithMessage("Title is null!")
                .NotEmpty().WithMessage("Title is empty!");
        }
    }
}
