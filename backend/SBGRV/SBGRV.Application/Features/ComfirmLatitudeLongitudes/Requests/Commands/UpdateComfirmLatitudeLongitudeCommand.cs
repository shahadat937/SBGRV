using MediatR;
using SBGRV.Application.DTOS.ComfirmLatitudeLongitude;
using SBGRV.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.ComfirmLatitudeLongitudes.Requests.Commands
{
    public class UpdateComfirmLatitudeLongitudeCommand : IRequest<BaseCommandResponse>
    {
        public ComfirmLatitudeLongitudeDto ComfirmLatitudeLongitudeDto { get; set; } = null!;
    }
}
