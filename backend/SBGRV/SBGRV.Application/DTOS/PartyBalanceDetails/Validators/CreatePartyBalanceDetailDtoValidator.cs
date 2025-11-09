using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.PartyBalanceDetails.Validators
{
    public class CreatePartyBalanceDetailDtoValidator : AbstractValidator<CreatePartyBalanceDetailDto>
    {
        public CreatePartyBalanceDetailDtoValidator()
        {
            // Include base rules from PartyBalanceDetailDtoValidator
            Include(new PartyBalanceDetailDtoValidator());
        }
    }
}
