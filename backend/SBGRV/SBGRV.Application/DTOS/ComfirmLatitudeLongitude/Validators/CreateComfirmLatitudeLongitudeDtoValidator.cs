using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.ComfirmLatitudeLongitude.Validators
{
    public class CreateComfirmLatitudeLongitudeDtoValidator : AbstractValidator<ComfirmLatitudeLongitudeDto>
    {
        public CreateComfirmLatitudeLongitudeDtoValidator()
        {
            Include(new ComfirmLatitudeLongitudeDtoValidator());
        }
    }
}
