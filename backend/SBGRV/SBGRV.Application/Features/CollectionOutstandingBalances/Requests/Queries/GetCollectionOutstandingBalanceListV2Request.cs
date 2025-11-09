using MediatR;
using SBGRV.Application.DTOS.BusinessLine;
using SBGRV.Application.DTOS.CollectionOutstandingBalance;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.Models;
using SBGRV.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.CollectionOutstandingBalances.Requests.Queries
{

    public class GetCollectionOutstandingBalanceListV2Request : IRequest<QueryResponse<PagedResult<CollectionOutstandingBalanceDto>>>
    {
        public QueryParams? queryParams { get; set; }
    }
}
