using MediatR;
using SBGRV.Application.Attributes;
using SBGRV.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.CollectionOutstandingBalances.Requests.Commands
{
    [AuditTable("CollectionOutstandingBalances")]
    public class DeleteCollectionOutstandingBalanceCommand : IRequest<BaseCommandResponse>
    {
        public int Id { get; set; }
    }
}
