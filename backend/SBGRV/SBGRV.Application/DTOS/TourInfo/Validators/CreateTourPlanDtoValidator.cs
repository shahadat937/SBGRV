using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.TourInfo.Validators
{
    public class CreateTourPlanDtoValidator : AbstractValidator<CreateTourPlanDto>
    {
        public CreateTourPlanDtoValidator()
        {
            Include(new TourPlanDtoValidator());
        }
    }
}
