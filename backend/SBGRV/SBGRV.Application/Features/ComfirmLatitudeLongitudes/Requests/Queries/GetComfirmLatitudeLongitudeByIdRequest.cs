using MediatR;
using SBGRV.Application.DTOS.ComfirmLatitudeLongitude;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.ComfirmLatitudeLongitudes.Requests.Queries
{
    public class GetComfirmLatitudeLongitudeByIdRequest : IRequest<ComfirmLatitudeLongitudeDto>
    {
        public int Id { get; set; }
    }
}
