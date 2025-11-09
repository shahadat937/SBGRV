using SBGRV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Domain
{

    public class PartyBalanceHistory: BaseDomainEntity
    {
        public int Id { get; set; }
        public int? PartyBalanceDetailId { get; set; }
        public int? PartyBalanceId { get; set; }
        public int? BusinessLineId { get; set; }
        public decimal? Balance { get; set; }
        public DateOnly? BalanceAsOfDate { get; set; }
        public decimal? SAPBalance { get; set; }
        public string AssignedUser { get; set; }
        public string AssignedDate { get; set; } // Stored as nvarchar(100)
        public string Status { get; set; }

        // Optional navigation properties
        public PartyBalance PartyBalance { get; set; }
        public BusinessLine BusinessLine { get; set; }
        public PartyBalanceDetail PartyBalanceDetail { get; set; }
    }

}
