using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.Party.Validators
{
    public class CreatePartyDtoValidator : AbstractValidator<CreatePartyDto>
    {
        public CreatePartyDtoValidator()
        {
            Include(new PartyDtoValidator());
        }
    }
}
