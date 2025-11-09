using MediatR;
using SBGRV.Application.DTOS.RecoveryCollection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.RecoveryCollections.Requests.Queries
{
    public class GetPartyBalanceRecoveryByBalanceIdRequest : IRequest<List<PartyBalanceRecoveryDto>>
    {
        public int CollectionBalanceId { get; set; }
    }
}
