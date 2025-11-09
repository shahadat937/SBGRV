using MediatR;
using SBGRV.Application.Attributes;
using SBGRV.Application.DTOS.CollectionOutstandingBalance;
using SBGRV.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.CollectionOutstandingBalances.Requests.Commands
{
    // Update Command
    [AuditTable("CollectionOutstandingBalances")]
    public class UpdateCollectionOutstandingBalanceCommand : IRequest<BaseCommandResponse>
    {
        public UpdateCollectionOutstandingBalanceDto CollectionOutstandingBalanceDto { get; set; } = null!;
    }
}
