using FluentValidation;
using Pet2.UseCase.Products.Queries.GetByNameQuery;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Products.Validators
{
    public class GetByNameQueryValidator : AbstractValidator<GetByNameQuery>
    {
        public GetByNameQueryValidator()
        {
            RuleFor(c => c.Name)
                .NotNull().WithMessage("Name is null!")
                .NotEmpty().WithMessage("Name is empty!");
        }
    }
}
