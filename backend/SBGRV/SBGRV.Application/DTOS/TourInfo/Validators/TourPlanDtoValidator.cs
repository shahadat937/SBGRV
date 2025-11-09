using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.TourInfo.Validators
{
    public class TourPlanDtoValidator : AbstractValidator<ITourPlanDto>
    {
        public TourPlanDtoValidator()
        {
            RuleFor(x => x.AssignedUser)
                .NotEmpty().WithMessage("AssignedUser is required.")
                .MaximumLength(100);

            RuleFor(x => x.TourStatus)
                .MaximumLength(10);

            RuleFor(x => x.TourDetails)
                .MaximumLength(1000);

            // Optional: validate foreign keys
            RuleFor(x => x.PartyId)
                .GreaterThan(0).When(x => x.PartyId.HasValue)
                .WithMessage("PartyId must be greater than 0 if provided.");
        }
    }
}
