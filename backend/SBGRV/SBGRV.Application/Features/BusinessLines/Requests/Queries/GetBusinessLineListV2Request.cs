using MediatR;
using SBGRV.Application.DTOS.BusinessLine;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.Models;
using SBGRV.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.BusinessLines.Requests.Queries
{
    public class GetBusinessLineListV2Request : IRequest<QueryResponse<PagedResult<BusinessLineDto>>>
    {
        public QueryParams? queryParams { get; set; }
    }
}
