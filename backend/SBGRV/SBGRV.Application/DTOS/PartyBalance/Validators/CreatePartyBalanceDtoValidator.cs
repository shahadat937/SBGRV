using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.PartyBalance.Validators
{
    public class CreatePartyBalanceDtoValidator : AbstractValidator<CreatePartyBalanceDto>
    {
        public CreatePartyBalanceDtoValidator()
        {
            Include(new PartyBalanceDtoValidator());
        }
    }
}
