using MediatR;
using SBGRV.Application.Attributes;
using SBGRV.Application.DTOS.Executive;
using SBGRV.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Executives.Requests.Commands
{
    [AuditTable("Executives")]
    public class UpdateExecutiveCommand : IRequest<BaseCommandResponse>
    {
        public UpdateExecutiveDto ExecutiveDto { get; set; } = null!;
    }
}
