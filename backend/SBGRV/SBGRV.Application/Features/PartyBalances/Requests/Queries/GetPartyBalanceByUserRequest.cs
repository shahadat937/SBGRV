using MediatR;
using SBGRV.Application.DTOS.PartyBalance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.PartyBalances.Requests.Queries
{
    public class GetPartyBalanceByUserRequest : IRequest<List<CollectionByUserDto>>
    {
        public string AssignedUser { get; set; }
    }
}
