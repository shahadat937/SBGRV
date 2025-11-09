using MediatR;
using SBGRV.Application.DTOS.BloodGroup;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.BloodGroups.Requests.Queries
{
    public class GetBloodGroupListRequest : IRequest<PagedResult<BloodGroupDto>>
    {
        public QueryParams QueryParams { get; set; }
    }
}
