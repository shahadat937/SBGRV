using MediatR;
using SBGRV.Application.DTOS.TourInfo;
using SBGRV.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.TourInfos.Requests.Queries
{

    public class GetPendingTourDatesRequest : IRequest<PendingTourDateDto>
    {

        public string AssignedUser { get; set; }
        public int PartyBalanceDetailId { get; set; }

    }

}
