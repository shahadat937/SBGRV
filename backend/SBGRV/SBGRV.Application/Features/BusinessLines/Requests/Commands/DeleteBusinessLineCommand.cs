using MediatR;
using SBGRV.Application.Attributes;
using SBGRV.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.BusinessLines.Requests.Commands
{
    [AuditTable("BusinessLines")]
    public class DeleteBusinessLineCommand : IRequest<BaseCommandResponse>
    {
        public int BusinesslineId { get; set; }
    }
}
