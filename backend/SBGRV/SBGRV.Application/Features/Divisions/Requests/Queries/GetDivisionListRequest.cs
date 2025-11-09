using MediatR;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.DTOS.Division;
using SBGRV.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Divisions.Requests.Queries
{
    public class GetDivisionListRequest : IRequest<PagedResult<DivisionDto>>
    {
        public QueryParams QueryParams { get; set; } = null!;
    }
}
