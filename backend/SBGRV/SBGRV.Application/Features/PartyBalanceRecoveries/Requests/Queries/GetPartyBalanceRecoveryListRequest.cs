using MediatR;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.DTOS.RecoveryCollection;
using SBGRV.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.RecoveryCollections.Requests.Queries
{
    public class GetPartyBalanceRecoveryListRequest : IRequest<PagedResult<PartyBalanceRecoveryDto>>
    {
        public QueryParams QueryParams { get; set; } = new QueryParams();
    }
}
