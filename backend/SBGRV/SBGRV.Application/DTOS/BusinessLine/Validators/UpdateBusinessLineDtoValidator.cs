using FluentValidation;
using SBGRV.Application.DTOS.BloodGroup;
using SBGRV.Application.DTOS.BloodGroup.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.BusinessLine.Validators
{
    public class UpdateBusinessLineDtoValidator : AbstractValidator<BusinessLineDto>
    {
        public UpdateBusinessLineDtoValidator()
        {
            Include(new BusinessLineDtoValidator());

            RuleFor(p => p.BusinesslineId).NotNull().WithMessage("{PropertyName} must be present");
        }
    }
}
