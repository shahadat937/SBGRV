using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.PartyBalanceRecovery
{
    public class PartyBalanceRecoveryByUserDto
    {

        public Guid CreatedBy { get; set; }
        public string PartyName { get; set; }
        public DateTime DateCreated { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string Remarks { get; set; }

    }
}
