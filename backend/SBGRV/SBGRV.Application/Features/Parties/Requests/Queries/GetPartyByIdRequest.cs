using MediatR;
using SBGRV.Application.DTOS.Party;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Parties.Requests.Queries
{
    public class GetPartyByIdRequest : IRequest<PartyDto>
    {
        public int Id { get; set; }
    }
}
