using MediatR;
using SBGRV.Application.DTOS.PartyBalance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.PartyBalances.Requests.Queries
{
    public class GetPartyBalanceByIdRequest : IRequest<PartyBalanceDto>
    {
        public int PartyBalanceId { get; set; }
    }
}
