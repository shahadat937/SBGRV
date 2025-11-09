using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.Executive.Validators
{
    public class ExecutiveDtoValidator : AbstractValidator<IExecutiveDto>
    {
        public ExecutiveDtoValidator()
        {
       
            RuleFor(x => x.ExecutiveName).NotEmpty().WithMessage("ExecutiveName is required.")
                                          .MaximumLength(50);
            RuleFor(x => x.Designation).MaximumLength(50);
            RuleFor(x => x.PFNumber).MaximumLength(50);
            RuleFor(x => x.PhoneNo).MaximumLength(50);
            RuleFor(x => x.EmailAddress).EmailAddress().When(x => !string.IsNullOrEmpty(x.EmailAddress))
                                         .MaximumLength(50);
        }
    }
}
