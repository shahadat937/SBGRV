using MediatR;
using SBGRV.Application.Attributes;
using SBGRV.Application.DTOS.PartyBalanceDetails;
using SBGRV.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.PartyBalanceDetails.Requests.Commands
{
    [AuditTable("PartyBalanceDetails")]
    public class CreatePartyBalanceDetailCommand : IRequest<BaseCommandResponse>
    {
        public CreatePartyBalanceDetailDto PartyBalanceDetailDto { get; set; }
    }
}
