using MediatR;
using SBGRV.Application.DTOS.District;
using SBGRV.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Districts.Requests.Queries
{
    public class GetSelectedDistrictRequest : IRequest<List<SelectedModel>> 
    { 
    
    }
}
