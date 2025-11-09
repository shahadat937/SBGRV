using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.PartyBalance
{
    public interface IPartyBalanceDto
    {
        int? PartyId { get; set; }
        string PartyCode { get; set; }
        string PartySAPCode { get; set; }
        int? ExecutiveId { get; set; }
    }
}
