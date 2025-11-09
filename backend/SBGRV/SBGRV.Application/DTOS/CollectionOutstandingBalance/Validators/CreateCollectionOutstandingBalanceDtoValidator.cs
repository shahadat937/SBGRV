using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.CollectionOutstandingBalance.Validators
{
    public class CreateCollectionOutstandingBalanceDtoValidator : AbstractValidator<CreateCollectionOutstandingBalanceDto>
    {
        public CreateCollectionOutstandingBalanceDtoValidator()
        {
            Include(new CollectionOutstandingBalanceDtoValidator());
        }
    }
}
