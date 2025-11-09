using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.Executive.Validators
{
    public class CreateExecutiveDtoValidator : AbstractValidator<CreateExecutiveDto>
    {
        public CreateExecutiveDtoValidator()
        {
            Include(new ExecutiveDtoValidator());
        }
    }
}
