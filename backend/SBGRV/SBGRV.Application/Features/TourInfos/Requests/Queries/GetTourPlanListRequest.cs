using MediatR;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.DTOS.TourInfo;
using SBGRV.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.TourInfos.Requests.Queries
{
    public class GetTourPlanListRequest : IRequest<PagedResult<TourPlanDto>>
    {
        public QueryParams QueryParams { get; set; } = null!;
    }
}
