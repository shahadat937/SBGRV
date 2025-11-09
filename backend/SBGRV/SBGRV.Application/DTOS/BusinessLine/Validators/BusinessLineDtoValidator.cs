using FluentValidation;
using SBGRV.Application.DTOS.BloodGroup;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.BusinessLine.Validators
{
    public class BusinessLineDtoValidator : AbstractValidator<IBusinessLineDto>
    {
        public BusinessLineDtoValidator()
        {
            RuleFor(p => p.BusinesslineName)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .NotNull()
                .MaximumLength(50).WithMessage("{PropertyName} must not exceed 50 characters.");


        }
    }
}
