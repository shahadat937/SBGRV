using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.PartyBalance
{
    public class UpdatePartyBalanceDto : IPartyBalanceDto
    {
        public int PartyBalanceId { get; set; }
        public int? PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartySAPCode { get; set; }
        public int? ExecutiveId { get; set; }
    }
}
