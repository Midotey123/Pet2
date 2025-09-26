using FluentValidation;
using Pet2.UseCase.Orders.Commands.CreateOrderCommand;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Orders.Validators
{
    public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
    {
        public int UserId { get; set; }
        public int[] ProductsIds { get; set; }
        public CreateOrderCommandValidator()
        {
            //RuleFor(c => c.UserId)
            //    .GreaterThan(0).WithMessage("UserId is less than 1!");
            RuleFor(c => c.ProductsIds)
                .Must(pI => pI.Length > 0).WithMessage("ProductsIds count is 0!")
                .ForEach(pI => pI.GreaterThan(0).WithMessage("Product's id is less than 1!"));
        }
    }
}
