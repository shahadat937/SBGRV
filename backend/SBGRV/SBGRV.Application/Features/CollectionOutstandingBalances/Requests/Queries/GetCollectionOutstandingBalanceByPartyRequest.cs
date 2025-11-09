using MediatR;
using SBGRV.Application.DTOS.CollectionOutstandingBalance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.CollectionOutstandingBalances.Requests.Queries
{
    public class GetCollectionOutstandingBalanceByPartyRequest : IRequest<List<CollectionOutstandingBalanceDto>>
    {
        public int PartyId { get; set; }
    }
}
