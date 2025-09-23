using FluentValidation;
using Pet2.UseCase.Products.Commands.CreateProductCommand;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Products.Validators
{
    public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
    {
        public CreateProductCommandValidator()
        {
            RuleFor(c => c.Name)
                .NotNull().WithMessage("Name is null!")
                .NotEmpty().WithMessage("Name is empty!");
            RuleFor(c => c.Size)
                .GreaterThan(0).WithMessage("Size is less than 1!");
            RuleFor(c => c.Price)
                .GreaterThan(0).WithMessage("Price is less than 1!");
            RuleFor(c => c.CompanyId)
                .GreaterThan(0).WithMessage("CompanyId is less than 1!");
        }
    }
}
