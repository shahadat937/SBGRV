using MediatR;
using SBGRV.Application.DTOS.District;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Districts.Requests.Queries
{
    public class GetAllDistrictByDivisionIdRequest : IRequest<List<DistrictDto>>

    {
        public int Division_Id { get; set; }
    }
}
