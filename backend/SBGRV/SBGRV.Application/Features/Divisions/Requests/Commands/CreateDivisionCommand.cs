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
    public class CreateDivisionCommand : IRequest<BaseCommandResponse>
    {
        public CreateDivisionDto DivisionDto { get; set; } = null!;
    }

}
