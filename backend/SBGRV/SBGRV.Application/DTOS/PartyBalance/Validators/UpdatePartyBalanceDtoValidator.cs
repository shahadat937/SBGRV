using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.PartyBalance.Validators
{
    public class UpdatePartyBalanceDtoValidator : AbstractValidator<UpdatePartyBalanceDto>
    {
        public UpdatePartyBalanceDtoValidator()
        {
            Include(new PartyBalanceDtoValidator());

            RuleFor(p => p.PartyBalanceId)
                .GreaterThan(0).WithMessage("{PropertyName} must be greater than zero.");
        }
    }
}
