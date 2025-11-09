using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.TourInfo.Validators
{
    public class UpdateTourPlanDtoValidator : AbstractValidator<UpdateTourPlanDto>
    {
        public UpdateTourPlanDtoValidator()
        {
            Include(new TourPlanDtoValidator());

            RuleFor(x => x.TourId)
                .GreaterThan(0)
                .WithMessage("TourId is required for updating a tour plan.");
        }
    }
}
