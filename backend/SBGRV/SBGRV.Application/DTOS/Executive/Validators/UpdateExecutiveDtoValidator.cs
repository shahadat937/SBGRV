using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.Executive.Validators
{
    public class UpdateExecutiveDtoValidator : AbstractValidator<UpdateExecutiveDto>
    {
        public UpdateExecutiveDtoValidator()
        {
            RuleFor(x => x.ExecutiveId)
                .GreaterThan(0).WithMessage("ExecutiveId must be greater than 0.");

            Include(new ExecutiveDtoValidator());
        }
    }
}
