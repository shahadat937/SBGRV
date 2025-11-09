using MediatR;
using SBGRV.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Divisions.Requests.Queries
{
    public class GetSelectedDivisionRequest : IRequest<List<SelectedModel>>
    {
    }
}
