using MediatR;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.DTOS.Thana;
using SBGRV.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Thanas.Requests.Queries
{
    public class GetThanaListRequest : IRequest<PagedResult<ThanaDto>>
    {
        public QueryParams QueryParams { get; set; } = null!;
    }

}
