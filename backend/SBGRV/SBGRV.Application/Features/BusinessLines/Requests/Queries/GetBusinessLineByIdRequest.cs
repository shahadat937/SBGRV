using MediatR;
using SBGRV.Application.DTOS.BusinessLine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.BusinessLines.Requests.Queries
{
    public class GetBusinessLineByIdRequest : IRequest<BusinessLineDto>
    {
        public int BusinesslineId { get; set; }
    }
}
