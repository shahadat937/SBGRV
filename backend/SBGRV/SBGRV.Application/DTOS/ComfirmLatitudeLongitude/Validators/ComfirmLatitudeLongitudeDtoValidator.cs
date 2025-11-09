using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.ComfirmLatitudeLongitude.Validators
{
    public class ComfirmLatitudeLongitudeDtoValidator : AbstractValidator<IComfirmLatitudeLongitudeDto>
    {
        public ComfirmLatitudeLongitudeDtoValidator()
        {
            RuleFor(x => x.Latitude)
                .NotNull().WithMessage("Latitude is required.")
                .InclusiveBetween(-90, 90).WithMessage("Latitude must be between -90 and 90.");

            RuleFor(x => x.Longitude)
                .NotNull().WithMessage("Longitude is required.")
                .InclusiveBetween(-180, 180).WithMessage("Longitude must be between -180 and 180.");
        }
    }
}
