using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.BloodGroup.Validators
{
    public class UpdateBloodGroupDtoValidator : AbstractValidator<BloodGroupDto>
    {
        public UpdateBloodGroupDtoValidator()
        {
            Include(new BloodGroupDtoValidator());

            RuleFor(p => p.Id).NotNull().WithMessage("{PropertyName} must be present");
        }
    }
}
