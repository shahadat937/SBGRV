using MediatR;
using SBGRV.Application.DTOS.Party;
using SBGRV.Application.DTOS.TourInfo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.TourInfos.Requests.Queries
{

    public class GetTourInfoByUserRequest: IRequest<List<MyAssignedPartyDto>>
    {
        public string AssignedUserId { get; set; }
    }

}
