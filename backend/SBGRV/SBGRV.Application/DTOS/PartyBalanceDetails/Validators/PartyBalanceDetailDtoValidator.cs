using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.PartyBalanceDetails.Validators
{
    public class PartyBalanceDetailDtoValidator : AbstractValidator<IPartyBalanceDetailDto>
    {
        public PartyBalanceDetailDtoValidator()
        {
            RuleFor(x => x.PartyBalanceId)
                .GreaterThan(0).WithMessage("PartyBalanceId must be greater than zero.");

            RuleFor(x => x.BusinessLineId)
                .GreaterThan(0).WithMessage("BusinessLineId must be greater than zero.");

            RuleFor(x => x.Balance)
                .GreaterThanOrEqualTo(0).WithMessage("Balance cannot be negative.");

            RuleFor(x => x.SAPBalance)
                .GreaterThanOrEqualTo(0).WithMessage("SAPBalance cannot be negative.");

            RuleFor(x => x.AssignedUser)
                .NotEmpty().WithMessage("AssignedUser is required.")
                .MaximumLength(100).WithMessage("AssignedUser cannot exceed 100 characters.");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Status is required.")
                .MaximumLength(50).WithMessage("Status cannot exceed 50 characters.");

            RuleFor(x => x.AssignedDate)
                .NotEmpty().WithMessage("AssignedDate is required.")
                .GreaterThanOrEqualTo(DateTime.Today).WithMessage("AssignedDate cannot be in the Past.");

        }
    }
}
