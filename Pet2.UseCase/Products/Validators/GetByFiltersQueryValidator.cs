using FluentValidation;
using Pet2.UseCase.Products.Queries.GetByFilterQuery;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Products.Validators
{
    public class GetByFiltersQueryValidator : AbstractValidator<GetByFiltersQuery>
    {
        public GetByFiltersQueryValidator()
        {
            RuleFor(c => c.PageNum)
                .GreaterThan(0).WithMessage("PageNum is less than 1!");
            RuleFor(c => c.PageSize)
                .GreaterThan(0).WithMessage("PageSize is less than 1!");
            RuleFor(c => c.Size)
                .GreaterThan(0).WithMessage("Size is less than 1!");
            RuleFor(c => c.MinPrice)
                .GreaterThan(0).WithMessage("MinPrice is less than 1!");
            RuleFor(c => c.MaxPrice)
                .GreaterThan(0).WithMessage("MaxPrice is less than 1!");
            RuleFor(c => c.CompanyId)
                .GreaterThan(0).WithMessage("CompanyId is less than 1!");
        }
    }
}
