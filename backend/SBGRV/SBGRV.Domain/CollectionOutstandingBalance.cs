using SBGRV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Domain
{
    public class CollectionOutstandingBalance:BaseDomainEntity
    {
        public int Id { get; set; }
        public int? PartyId { get; set; }
        public int? ExecutiveId { get; set; }
        public decimal? BalanceAmount { get; set; }
        public DateTime? BalanceDate { get; set; }
        public decimal? OutStandingAmount { get; set; }
        public DateTime? OutStandingAmountDate { get; set; }
        public decimal? SAPOutStandingBalance { get; set; }
        public decimal? DifferenceAmount { get; set; }
        public DateTime? DifferenceAmountDate { get; set; }
        public decimal? DisputeAmount { get; set; }
        public decimal? TissueDueAmount { get; set; }
        public decimal? A4DueAmount { get; set; }
        public decimal? HygieneDueAmount { get; set; }

        // Navigation properties if needed
         public Party? Party { get; set; }
         public Executive? Executive { get; set; }
    }
}
