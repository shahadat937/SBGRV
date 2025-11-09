using MediatR;
using SBGRV.Application.Attributes;
using SBGRV.Application.DTOS.Thana;
using SBGRV.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Thanas.Requests.Commands
{
    [AuditTable("Thanas")]
    public class CreateThanaCommand : IRequest<BaseCommandResponse>
    {
        public CreateThanaDto ThanaDto { get; set; } = null!;
    }
}
