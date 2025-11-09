using MediatR;
using SBGRV.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.TourInfos.Requests.Queries
{
    public class GetSelectedTourPlanListRequest : IRequest<List<SelectedModel>>
    {
        // Optional: Add any filtering parameters if needed
    }
}
