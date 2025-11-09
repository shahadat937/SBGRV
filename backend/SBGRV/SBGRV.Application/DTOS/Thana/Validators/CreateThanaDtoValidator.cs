using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.Thana.Validators
{
    public class CreateThanaDtoValidator : AbstractValidator<CreateThanaDto>
    {
        public CreateThanaDtoValidator()
        {
            Include(new ThanaDtoValidator());
        }
    }
}
