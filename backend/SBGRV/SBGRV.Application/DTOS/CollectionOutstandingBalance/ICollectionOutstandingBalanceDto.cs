using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.CollectionOutstandingBalance
{
    public interface ICollectionOutstandingBalanceDto
    {
       // int Id { get; set; }
        int? PartyId { get; set; }
        int? ExecutiveId { get; set; }
        decimal? BalanceAmount { get; set; }
        DateTime? BalanceDate { get; set; }
        decimal? OutStandingAmount { get; set; }
        DateTime? OutStandingAmountDate { get; set; }
        decimal? SAPOutStandingBalance { get; set; }
        decimal? DifferenceAmount { get; set; }
        DateTime? DifferenceAmountDate { get; set; }
        decimal? DisputeAmount { get; set; }
        decimal? TissueDueAmount { get; set; }
        decimal? A4DueAmount { get; set; }
        decimal? HygieneDueAmount { get; set; }
    }
}
