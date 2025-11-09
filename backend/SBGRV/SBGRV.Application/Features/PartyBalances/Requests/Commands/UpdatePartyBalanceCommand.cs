using MediatR;
using SBGRV.Application.Attributes;
using SBGRV.Application.DTOS.PartyBalance;
using SBGRV.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.PartyBalances.Requests.Commands
{
    [AuditTable("PartyBalances")]
    public class UpdatePartyBalanceCommand : IRequest<BaseCommandResponse>
    {
        public UpdatePartyBalanceDto PartyBalanceDto { get; set; }
    }
}
