using MediatR;
using SBGRV.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.ComfirmLatitudeLongitudes.Requests.Commands
{
    public class DeleteComfirmLatitudeLongitudeCommand : IRequest<BaseCommandResponse>
    {
        public int Id { get; set; }
    }
}
