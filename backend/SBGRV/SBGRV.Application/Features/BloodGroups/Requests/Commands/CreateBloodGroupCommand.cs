using MediatR;
using SBGRV.Application.Attributes;
using SBGRV.Application.DTOS.BloodGroup;
using SBGRV.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.BloodGroups.Requests.Commands
{
    [AuditTable("BloodGroups")]
    public class CreateBloodGroupCommand : IRequest<BaseCommandResponse>
    {
        public CreateBloodGroupDto BloodGroupDto { get; set; }
    }
}
