using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.Division.Validators
{
    public class DivisionDtoValidator : AbstractValidator<IDivisionDto>
    {
        public DivisionDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Division Name is required.")
                .MaximumLength(255).WithMessage("Division Name cannot exceed 255 characters.");
        }
    }
}
