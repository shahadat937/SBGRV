using MediatR;
using SBGRV.Application.DTOS.Executive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Executives.Requests.Queries
{
    public class GetExecutiveByIdRequest : IRequest<ExecutiveDto>
    {
        public int ExecutiveId { get; set; }
    }
}
