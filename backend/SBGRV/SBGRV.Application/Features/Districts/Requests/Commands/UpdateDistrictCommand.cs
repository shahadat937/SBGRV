using MediatR;
using SBGRV.Application.Attributes;
using SBGRV.Application.DTOS.District;
using SBGRV.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Districts.Requests.Commands
{
    [AuditTable("Districts")]
    public class UpdateDistrictCommand : IRequest<BaseCommandResponse>
    {
        public UpdateDistrictDto DistrictDto { get; set; } = null!;
    }
}
