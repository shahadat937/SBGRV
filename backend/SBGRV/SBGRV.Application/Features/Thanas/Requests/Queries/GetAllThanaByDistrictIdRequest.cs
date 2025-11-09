using MediatR;
using SBGRV.Application.DTOS.Thana;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Thanas.Requests.Queries
{
    public class GetAllThanaByDistrictIdRequest : IRequest<List<ThanaDto>>
    {
        public int DistrictId { get; set; }
    }
}
