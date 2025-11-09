using MediatR;
using SBGRV.Application.DTOS.CollectionOutstandingBalance;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.CollectionOutstandingBalances.Requests.Queries
{
    public class GetCollectionOutstandingBalanceListRequest : IRequest<PagedResult<CollectionOutstandingBalanceDto>>
    {
        public QueryParams QueryParams { get; set; } = new QueryParams();
    }
}
