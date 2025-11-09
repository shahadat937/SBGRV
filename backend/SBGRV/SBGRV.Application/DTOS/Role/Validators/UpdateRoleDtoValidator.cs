using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.Role.Validators
{
    public class UpdateRoleDtoValidator : AbstractValidator<RoleDto>
    {
        public UpdateRoleDtoValidator()
        {
            Include(new IRoleDtoValidator());

            RuleFor(p => p.RoleId).NotNull().WithMessage("{PropertyName} must be present");
        }
    }
}
