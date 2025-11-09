using MediatR;
using SBGRV.Application.DTOS.Party;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.TourInfos.Requests.Queries
{
    public class GetMyAssignedPartiesRequest : IRequest<List<PartyDto>>
    {
        public string AssignedUser { get; set; }
    }
}
