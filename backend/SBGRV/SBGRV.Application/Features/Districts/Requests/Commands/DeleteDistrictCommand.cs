using MediatR;
using SBGRV.Application.Attributes;
using SBGRV.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Districts.Requests.Commands
{
    [AuditTable("Districts")]
    public class DeleteDistrictCommand : IRequest<BaseCommandResponse>
    {
        public int Id { get; set; }
    }
}
