using MediatR;
using SBGRV.Application.DTOS.Thana;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Thanas.Requests.Queries
{
    public class GetThanaByIdRequest : IRequest<ThanaDto>
    {
        public int Id { get; set; }
    }
}
