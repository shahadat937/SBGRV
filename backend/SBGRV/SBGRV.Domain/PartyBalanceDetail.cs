using SBGRV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Domain
{
    public class PartyBalanceDetail: BaseDomainEntity
    {
        public int PartyBalanceDetailId { get; set; }

        // Foreign Keys
        public int? PartyBalanceId { get; set; }
        public int? BusinessLineId { get; set; }

        // Core Fields
        public decimal? Balance { get; set; }
        public DateOnly? BalanceAsOfDate { get; set; }
        public decimal? SAPBalance { get; set; }

        public string? AssignedUser { get; set; }
        public DateTime? AssignedDate { get; set; }
        public string? Status { get; set; }
        public bool? IsCurrentBalance { get; set; }


        // ✅ Navigation Properties (Relationships)
       // public virtual PartyBalance? PartyBalance { get; set; }
        public virtual BusinessLine? BusinessLine { get; set; }
    }
}
