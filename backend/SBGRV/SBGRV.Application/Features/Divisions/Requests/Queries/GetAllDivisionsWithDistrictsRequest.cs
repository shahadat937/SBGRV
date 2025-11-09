using MediatR;
using SBGRV.Application.DTOS.District;
using SBGRV.Application.DTOS.Division;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Divisions.Requests.Queries
{
    public class GetAllDivisionsWithDistrictsRequest : IRequest<List<DivisionDto>>
    {

    }

}
