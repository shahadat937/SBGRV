using MediatR;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.DTOS.Party;
using SBGRV.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Parties.Requests.Queries
{
    public class GetPartyListRequest : IRequest<PagedResult<PartyDto>>
    {
        public QueryParams QueryParams { get; set; } = null!;
    }
}
