using MediatR;
using SBGRV.Application.Attributes;
using SBGRV.Application.DTOS.TourInfo;
using SBGRV.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.TourInfos.Requests.Commands
{
    [AuditTable("TourInfos")]
    public class CreateTourPlanCommand : IRequest<BaseCommandResponse>
    {
        public CreateTourPlanDto TourPlanDto { get; set; } = null!;
    }
}
