using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.RecoveryCollection.Validators
{
    public class CreatePartyBalanceRecoveryDtoValidator : AbstractValidator<CreatePartyBalanceRecoveryDto>
    {
        public CreatePartyBalanceRecoveryDtoValidator()
        {
            Include(new PartyBalanceRecoveryDtoValidator());
        }
    }
}
