using MediatR;
using SBGRV.Application.Attributes;
using SBGRV.Application.DTOS.Division;
using SBGRV.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Divisions.Requests.Commands
{
    [AuditTable("Divisions")]
    public class UpdateDivisionCommand : IRequest<BaseCommandResponse>
    {
        public UpdateDivisionDto DivisionDto { get; set; } = null!;
    }
}
