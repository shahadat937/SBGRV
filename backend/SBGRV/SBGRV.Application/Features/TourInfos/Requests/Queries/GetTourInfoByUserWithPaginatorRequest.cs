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
    public class GetTourInfoByUserWithPaginatorRequest : IRequest<PagedResult<MyAssignedPartyDto>>
    {
        public string LoginUserId { get; set; }

        public QueryParams QueryParams { get; set; } = null!;
    //    public int PageNumber { get; set; } = 1; // Default page = 1
      //  public int PageSize { get; set; } = 10;  // Default size = 10
    }
}
