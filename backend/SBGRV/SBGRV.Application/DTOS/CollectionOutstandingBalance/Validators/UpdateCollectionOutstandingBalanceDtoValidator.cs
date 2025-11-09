using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.CollectionOutstandingBalance.Validators
{
    public class UpdateCollectionOutstandingBalanceDtoValidator : AbstractValidator<UpdateCollectionOutstandingBalanceDto>
    {
        public UpdateCollectionOutstandingBalanceDtoValidator()
        {
            Include(new CollectionOutstandingBalanceDtoValidator());

            RuleFor(x => x.Id)
                .NotNull().WithMessage("Id is required for update.");
        }
    }
}
