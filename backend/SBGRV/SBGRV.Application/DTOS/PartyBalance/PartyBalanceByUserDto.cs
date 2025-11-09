using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.PartyBalance
{
    public class PartyBalanceByUserDto
    {
        public int PartyId { get; set; }
        public string PartyName { get; set; }
        public int BusinessLineId { get; set; }
        public string BusinessLineName { get; set; }
        public decimal Balance { get; set; }
        public DateTime? BalanceAsOfDate { get; set; }
        public string PartySAPCode { get; set; }
        public string PartyCode { get; set; }
        public string AssignedUser { get; set; }
    }
}
