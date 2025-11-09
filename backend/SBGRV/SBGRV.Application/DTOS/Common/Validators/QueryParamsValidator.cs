using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.Common.Validators
{
    public class QueryParamsValidator : AbstractValidator<QueryParams>
    {

        public int[] allowedPageSize = { 5, 10, 15, 20, 25, 50, 100, 200, 500, 1000 };
        public QueryParamsValidator()
        {
            // PageNumber is required and must be >= 1
            RuleFor(q => q.PageNumber)
                .NotEmpty().WithMessage("PageNumber is required.")
                .GreaterThanOrEqualTo(1).WithMessage("PageNumber must be at least 1.");

            // PageSize is required and must be >= 5 and in allowedPageSize
            RuleFor(q => q.PageSize)
                .NotEmpty().WithMessage("PageSize is required.")
                .GreaterThanOrEqualTo(5).WithMessage("PageSize must be at least 5.")
                .Custom((value, context) =>
                {
                    if (!allowedPageSize.Contains(value))
                    {
                        context.AddFailure($"PageSize must be one of {string.Join(", ", allowedPageSize)}.");
                    }
                });
        }
    }
}
