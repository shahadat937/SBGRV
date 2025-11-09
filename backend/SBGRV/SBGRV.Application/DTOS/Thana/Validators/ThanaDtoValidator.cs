using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.Thana.Validators
{
    public class ThanaDtoValidator : AbstractValidator<IThanaDto>
    {
        public ThanaDtoValidator()
        {
            RuleFor(x => x.District_Id)
                .NotEmpty().WithMessage("DistrictId is required.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Thana name is required.")
                .MaximumLength(255).WithMessage("Thana name cannot exceed 255 characters.");
        }
    }
}
