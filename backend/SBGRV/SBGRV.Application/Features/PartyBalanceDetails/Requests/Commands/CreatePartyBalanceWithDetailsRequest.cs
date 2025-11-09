using MediatR;
using SBGRV.Application.Attributes;
using SBGRV.Application.DTOS.PartyBalance;
using SBGRV.Application.DTOS.PartyBalanceDetails;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.PartyBalanceDetails.Requests.Commands
{
    [AuditTable("PartyBalanceDetails")]
    public class CreatePartyBalanceWithDetailsRequest : IRequest<BaseCommandResponse>
    {

        public CreatePartyBalanceDto PartyBalance { get; set; }
        public List<CreatePartyBalanceDetailDto> PartyBalanceDetails { get; set; }
    }
}
