using MediatR;
using SBGRV.Application.DTOS.Division;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Districts.Requests.Queries
{
    public class GetAllDivisionWithDistrictsRequest : IRequest<List<DivisionDto>>
    {

    }
}
