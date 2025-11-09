using MediatR;
using SBGRV.Application.DTOS.ComfirmLatitudeLongitude;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.ComfirmLatitudeLongitudes.Requests.Queries
{
    public class GetComfirmLatitudeLongitudeListRequest : IRequest<PagedResult<ComfirmLatitudeLongitudeDto>>
    {
        public QueryParams QueryParams { get; set; } = null!;
    }
}
