using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.BloodGroups.Requests.Commands
{
    public class DeleteBloodGroupCommand:IRequest
    {
        public int BloodGroupId { get; set; }
    }
}
