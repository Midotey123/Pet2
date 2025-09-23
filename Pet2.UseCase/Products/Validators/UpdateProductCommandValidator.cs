using FluentValidation;
using Pet2.UseCase.Products.Commands.UpdateProductCommand;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Products.Validators
{
    public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
    {
        public UpdateProductCommandValidator()
        {
            RuleFor(c => c.Id)
                .GreaterThan(0).WithMessage("Id is less than 1!");
            RuleFor(c => c.Name)
                .NotNull().WithMessage("Name is null!")
                .NotEmpty().WithMessage("Name is empty!");
            RuleFor(c => c.Size)
                .GreaterThan(0).WithMessage("Size is less than 1!");
            RuleFor(c => c.Price)
                .GreaterThan(0).WithMessage("Price is less than 1!");
        }
    }
}
