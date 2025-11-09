using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.RecoveryCollection.Validators
{
    public class UpdatePartyBalanceRecoveryDtoValidator : AbstractValidator<UpdatePartyBalanceRecoveryDto>
    {
        public UpdatePartyBalanceRecoveryDtoValidator()
        {
            Include(new PartyBalanceRecoveryDtoValidator());

            RuleFor(x => x.CollectionId)
                .NotNull().WithMessage("CollectionId is required for update.");
        }

        
    }
}
