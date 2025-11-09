using MediatR;
using SBGRV.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.BloodGroups.Requests.Queries
{
    public class GetSelectedBloodGroupRequest : IRequest<List<SelectedModel>>
    {

    }
}
