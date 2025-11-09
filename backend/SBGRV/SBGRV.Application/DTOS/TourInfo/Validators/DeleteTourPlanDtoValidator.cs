using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.TourInfo.Validators
{
    public class DeleteTourPlanDtoValidator : AbstractValidator<DeleteTourPlanDto>
    {
        public DeleteTourPlanDtoValidator()
        {
            RuleFor(x => x.TourId)
                .GreaterThan(0)
                .WithMessage("TourId is required to delete a tour plan.");
        }
    }
}
