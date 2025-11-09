using MediatR;
using SBGRV.Application.DTOS.Party;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Parties.Requests.Queries
{
    public class GetPartiesByExecutiveRequest : IRequest<List<PartyDto>>
    {
        public int ExecutiveId { get; set; }

        public GetPartiesByExecutiveRequest(int executiveId)
        {
            ExecutiveId = executiveId;
        }
    }
}
