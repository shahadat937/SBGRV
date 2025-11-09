using MediatR;
using SBGRV.Application.DTOS.PartyBalanceDetails;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.PartyBalanceDetails.Requests.Queries
{
    public class GetPartyBalanceDetailsByBusinessLineIdRequest : IRequest<List<PartyBalanceDetailDto>>
    {
        public int BusinessLineId { get; set; }
    }
}
