using MediatR;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.DTOS.Executive;
using SBGRV.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Executives.Requests.Queries
{
    public class GetExecutiveListRequest : IRequest<PagedResult<ExecutiveDto>>
    {
        public QueryParams QueryParams { get; set; } = null!;
    }
}
