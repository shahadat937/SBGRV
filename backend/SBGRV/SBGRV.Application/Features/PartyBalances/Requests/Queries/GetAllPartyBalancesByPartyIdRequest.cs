using MediatR;
using SBGRV.Application.DTOS.PartyBalance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.PartyBalances.Requests.Queries
{
    public class GetAllPartyBalancesByPartyIdRequest : IRequest<List<PartyBalanceDto>>
    {
        public int PartyId { get; set; }
    }
}
