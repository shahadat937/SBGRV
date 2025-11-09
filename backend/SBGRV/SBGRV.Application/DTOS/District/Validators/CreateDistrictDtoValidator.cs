using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.District.Validators
{
    public class CreateDistrictDtoValidator : AbstractValidator<CreateDistrictDto>
    {
        public CreateDistrictDtoValidator()
        {
            Include(new DistrictDtoValidator());
        }
    }
}
