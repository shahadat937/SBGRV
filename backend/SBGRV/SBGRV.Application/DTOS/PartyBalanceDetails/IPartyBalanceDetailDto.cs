using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.PartyBalanceDetails
{
    public interface IPartyBalanceDetailDto
    {
        int PartyBalanceId { get; set; }
        int BusinessLineId { get; set; }
        decimal Balance { get; set; }
        DateOnly? BalanceAsOfDate { get; set; }
        decimal SAPBalance { get; set; }
        string AssignedUser { get; set; }
        DateTime? AssignedDate { get; set; }
        string Status { get; set; }
        public bool? IsCurrentBalance { get; set; }
    }

}
