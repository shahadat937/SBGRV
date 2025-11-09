using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.Division.Validators
{
    public class UpdateDivisionDtoValidator : AbstractValidator<UpdateDivisionDto>
    {
        public UpdateDivisionDtoValidator()
        {
            Include(new DivisionDtoValidator());
            RuleFor(x => x.Id).NotEmpty().WithMessage("Division Id is required for update.");
        }
    }
}
