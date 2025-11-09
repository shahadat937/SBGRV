using MediatR;
using SBGRV.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Executives.Requests.Queries
{
    public class GetSelectedExecutiveListRequest : IRequest<List<SelectedModel>>
    {
        // Add filtering options here if needed in future
    }
}
