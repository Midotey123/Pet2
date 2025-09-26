using FluentValidation;
using Pet2.UseCase.Orders.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Orders.Validators
{
    public class GetAllOrdersByUserQueryValidator : AbstractValidator<GetAllOrdersByUserQuery>
    {
        public GetAllOrdersByUserQueryValidator()
        {
            //RuleFor(c => c.UserId)
            //    .GreaterThan(0).WithMessage("UserId is less than 1!");
        }
    }
}
