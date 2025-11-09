using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.PartyBalanceDetails.Validators
{
    public class UpdatePartyBalanceDetailDtoValidator : AbstractValidator<UpdatePartyBalanceDetailDto>
    {
        public UpdatePartyBalanceDetailDtoValidator()
        {
            // Include base rules from PartyBalanceDetailDtoValidator
            Include(new PartyBalanceDetailDtoValidator());

            // Add rule for ID
            RuleFor(x => x.PartyBalanceDetailId)
                .GreaterThan(0).WithMessage("{PropertyName} must be greater than zero.");
        }
    }
}
