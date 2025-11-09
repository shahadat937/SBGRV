using MediatR;
using SBGRV.Application.DTOS.BloodGroup;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.BloodGroups.Requests.Queries
{
    public class GetBloodGroupDetailRequest : IRequest<BloodGroupDto>
    {
        public int BloodGroupId { get; set; }
    }
}
