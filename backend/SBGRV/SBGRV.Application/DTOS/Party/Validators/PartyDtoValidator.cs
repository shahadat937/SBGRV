using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.Party.Validators
{
    public class PartyDtoValidator : AbstractValidator<IPartyDto>
    {
        public PartyDtoValidator()
        {
            RuleFor(p => p.PartyName)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .MaximumLength(250).WithMessage("{PropertyName} must not exceed 250 characters.");

            RuleFor(p => p.ContactNo)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .MaximumLength(50).WithMessage("{PropertyName} must not exceed 50 characters.");

            RuleFor(p => p.EmailAddress)
                .EmailAddress().When(p => !string.IsNullOrEmpty(p.EmailAddress))
                .WithMessage("Invalid email address format.");

            RuleFor(p => p.ExecutiveId)
                .GreaterThan(0).WithMessage("{PropertyName} must be greater than zero.");
        }
    }
}
