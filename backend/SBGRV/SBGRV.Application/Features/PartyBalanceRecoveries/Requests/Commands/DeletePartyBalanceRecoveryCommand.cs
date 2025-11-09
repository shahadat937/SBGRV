using MediatR;
using SBGRV.Application.Attributes;
using SBGRV.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.RecoveryCollections.Requests.Commands
{
    [AuditTable("PartyBalanceRecoveries")]
    public class DeletePartyBalanceRecoveryCommand : IRequest<BaseCommandResponse>
    {
        public int CollectionId { get; set; }
    }
}
