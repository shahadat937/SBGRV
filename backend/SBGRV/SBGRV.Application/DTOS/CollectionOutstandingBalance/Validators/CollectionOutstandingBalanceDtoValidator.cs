using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.CollectionOutstandingBalance.Validators
{
    public class CollectionOutstandingBalanceDtoValidator : AbstractValidator<ICollectionOutstandingBalanceDto>
    {
        public CollectionOutstandingBalanceDtoValidator()
        {
            RuleFor(x => x.PartyId).NotNull().WithMessage("PartyId is required.");
            RuleFor(x => x.ExecutiveId).NotNull().WithMessage("ExecutiveId is required.");
            RuleFor(x => x.BalanceAmount).GreaterThanOrEqualTo(0).When(x => x.BalanceAmount.HasValue);
            RuleFor(x => x.OutStandingAmount).GreaterThanOrEqualTo(0).When(x => x.OutStandingAmount.HasValue);
            RuleFor(x => x.SAPOutStandingBalance).GreaterThanOrEqualTo(0).When(x => x.SAPOutStandingBalance.HasValue);
            RuleFor(x => x.DifferenceAmount).GreaterThanOrEqualTo(0).When(x => x.DifferenceAmount.HasValue);
            RuleFor(x => x.DisputeAmount).GreaterThanOrEqualTo(0).When(x => x.DisputeAmount.HasValue);
            RuleFor(x => x.TissueDueAmount).GreaterThanOrEqualTo(0).When(x => x.TissueDueAmount.HasValue);
            RuleFor(x => x.A4DueAmount).GreaterThanOrEqualTo(0).When(x => x.A4DueAmount.HasValue);
            RuleFor(x => x.HygieneDueAmount).GreaterThanOrEqualTo(0).When(x => x.HygieneDueAmount.HasValue);
        }
    }
}
