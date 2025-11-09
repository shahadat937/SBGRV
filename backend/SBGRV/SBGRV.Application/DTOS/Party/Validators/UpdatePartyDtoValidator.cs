using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.Party.Validators
{
    public class UpdatePartyDtoValidator : AbstractValidator<UpdatePartyDto>
    {
        public UpdatePartyDtoValidator()
        {
            Include(new PartyDtoValidator());

            RuleFor(p => p.PartyId)
                .GreaterThan(0).WithMessage("{PropertyName} must be greater than zero.");
        }
    }
}
