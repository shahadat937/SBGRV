using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.PartyBalance.Validators
{
    public class DeletePartyBalanceDtoValidator : AbstractValidator<DeletePartyBalanceDto>
    {
        public DeletePartyBalanceDtoValidator()
        {
            RuleFor(p => p.PartyBalanceId)
                .GreaterThan(0).WithMessage("{PropertyName} must be greater than zero.");
        }
    }
}
