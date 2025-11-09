using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.ComfirmLatitudeLongitude.Validators
{
    public class UpdateComfirmLatitudeLongitudeDtoValidator : AbstractValidator<ComfirmLatitudeLongitudeDto>
    {
        public UpdateComfirmLatitudeLongitudeDtoValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id must be greater than 0 for update.");

            Include(new ComfirmLatitudeLongitudeDtoValidator());
        }
    }
}
