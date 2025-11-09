using MediatR;
using SBGRV.Application.DTOS.PartyBalanceRecovery;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.PartyBalanceRecoveries.Requests.Queries
{
    public class GetPartyBalanceRecoveryByUserRequest:IRequest<List<PartyBalanceRecoveryByUserDto>>
    {

        public Guid CreatedBy { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

    }
}
