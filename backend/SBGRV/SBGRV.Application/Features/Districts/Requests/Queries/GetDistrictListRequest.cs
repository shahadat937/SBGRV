using MediatR;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.DTOS.District;
using SBGRV.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Districts.Requests.Queries
{
    public class GetDistrictListRequest : IRequest<PagedResult<DistrictDto>>
    {
        public QueryParams QueryParams { get; set; } = null!;
    }
}
