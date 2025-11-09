using MediatR;
using SBGRV.Application.Attributes;
using SBGRV.Application.DTOS.Party;
using SBGRV.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Parties.Requests.Commands
{
    [AuditTable("Parties")]
    public class CreatePartyCommand : IRequest<BaseCommandResponse>
    {
        public CreatePartyDto PartyDto { get; set; } = null!;
    }
}
