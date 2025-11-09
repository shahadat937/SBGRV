using MediatR;
using SBGRV.Application.Attributes;
using SBGRV.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.PartyBalances.Requests.Commands
{
    [AuditTable("PartyBalances")]
    public class DeletePartyBalanceCommand : IRequest<BaseCommandResponse>
    {
        public int PartyBalanceId { get; set; }
    }
}
