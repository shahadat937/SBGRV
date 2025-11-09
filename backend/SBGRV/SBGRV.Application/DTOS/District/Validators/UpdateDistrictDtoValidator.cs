using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.District.Validators
{
    public class UpdateDistrictDtoValidator : AbstractValidator<UpdateDistrictDto>
    {
        public UpdateDistrictDtoValidator()
        {
            Include(new DistrictDtoValidator());

            RuleFor(x => x.Id)
                .NotNull().WithMessage("{PropertyName} is required.")
                .GreaterThan(0);
        }
    }
}
