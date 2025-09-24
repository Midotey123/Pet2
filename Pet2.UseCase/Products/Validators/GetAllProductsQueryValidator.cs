using FluentValidation;
using Pet2.UseCase.Products.Queries.GetAllProductsQuery;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Products.Validators
{
    public class GetAllProductsQueryValidator : AbstractValidator<GetAllProductsQuery>
    {
        public GetAllProductsQueryValidator()
        {
            RuleFor(c => c.PageNum)
                .GreaterThan(0).WithMessage("PageNum is less than 1!");
            RuleFor(c => c.PageSize)
                .GreaterThan(0).WithMessage("PageSize is less than 1!");
        }
    }
}
