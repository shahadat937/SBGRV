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
    public class CreateBusinessLineDtoValidator : AbstractValidator<CreateBusinessLineDto>
    {
        public CreateBusinessLineDtoValidator()
        {
            Include(new BusinessLineDtoValidator());
        }
    }
}
