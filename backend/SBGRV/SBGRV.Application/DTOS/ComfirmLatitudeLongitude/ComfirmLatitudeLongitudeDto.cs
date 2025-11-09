using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.ComfirmLatitudeLongitude
{
    public class ComfirmLatitudeLongitudeDto : IComfirmLatitudeLongitudeDto
    {
        public int Id { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
      
    }
}
