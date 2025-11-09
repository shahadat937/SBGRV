using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.PartyBalanceDetails
{
    public class UpdatePartyBalanceDetailDto : IPartyBalanceDetailDto
    {
        public int PartyBalanceDetailId { get; set; }  // ID needed for update
        public int PartyBalanceId { get; set; }
        public int BusinessLineId { get; set; }
        public decimal Balance { get; set; }
        public DateOnly? BalanceAsOfDate { get; set; }
        public decimal SAPBalance { get; set; }
        public string AssignedUser { get; set; }
        public DateTime? AssignedDate { get; set; }
        public string Status { get; set; }
        public bool? IsCurrentBalance { get; set; }
    }
}
