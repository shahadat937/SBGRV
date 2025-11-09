using FluentValidation;
using SBGRV.Application.DTOS.Party;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.RecoveryCollection.Validators
{
    public class PartyBalanceRecoveryDtoValidator : AbstractValidator<IPartyBalanceRecoveryDto>
    {
        public PartyBalanceRecoveryDtoValidator()
        {
            RuleFor(x => x.PartyBalanceDetailId)
                .NotNull().WithMessage("CollectionBalanceId is required.");

            RuleFor(x => x.CollectionDate)
                .NotEmpty().WithMessage("CollectionDate is required.");

            RuleFor(x => x.CollectionAmount)
                .GreaterThanOrEqualTo(0).WithMessage("CollectionAmount must be a positive number.");

            RuleFor(x => x.CollectionStatus)
                .MaximumLength(10).WithMessage("CollectionStatus cannot exceed 10 characters.");

            RuleFor(x => x.Remarks)
                .MaximumLength(500).WithMessage("Remarks cannot exceed 500 characters.");

            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90, 90).When(x => x.Latitude.HasValue)
                .WithMessage("Latitude must be between -90 and 90.");

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180, 180).When(x => x.Longitude.HasValue)
                .WithMessage("Longitude must be between -180 and 180.");

            RuleFor(x => x.PaymentMode)
                       .NotEmpty().WithMessage("PaymentMode is required.")
                       .MaximumLength(50).WithMessage("PaymentMode cannot exceed 50 characters.");

        }
    }
}
