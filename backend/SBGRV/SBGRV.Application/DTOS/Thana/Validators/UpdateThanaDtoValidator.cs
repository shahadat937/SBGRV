using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.Thana.Validators
{
    public class UpdateThanaDtoValidator : AbstractValidator<UpdateThanaDto>
    {
        public UpdateThanaDtoValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Thana Id is required for update.");

            Include(new ThanaDtoValidator());
        }
    }
}
