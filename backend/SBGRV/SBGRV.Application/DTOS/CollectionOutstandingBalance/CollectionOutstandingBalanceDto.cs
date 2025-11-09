using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.CollectionOutstandingBalance
{
    public class CollectionOutstandingBalanceDto : ICollectionOutstandingBalanceDto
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

        // Include names
        public string? PartyName { get; set; }
        public string? ExecutiveName { get; set; }
    }
}
