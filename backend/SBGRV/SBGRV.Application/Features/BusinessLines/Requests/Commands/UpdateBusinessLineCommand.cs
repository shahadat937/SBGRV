using MediatR;
using SBGRV.Application.Attributes;
using SBGRV.Application.DTOS.BloodGroup;
using SBGRV.Application.DTOS.BusinessLine;
using SBGRV.Application.DTOS.BusinessLine.Validators;
using SBGRV.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.BusinessLines.Requests.Commands
{
    [AuditTable("BusinessLines")]
    public class UpdateBusinessLineCommand : IRequest<BaseCommandResponse>
    {
        public BusinessLineDto BusinessLineDto { get; set; }
    }
}
