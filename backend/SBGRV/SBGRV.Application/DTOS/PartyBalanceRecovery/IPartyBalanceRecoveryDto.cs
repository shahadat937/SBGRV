using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.RecoveryCollection
{
    public interface IPartyBalanceRecoveryDto
    {
        int? PartyBalanceDetailId { get; set; }
        DateTime? CollectionDate { get; set; }
        decimal? CollectionAmount { get; set; }
        string? CollectionStatus { get; set; }
        string? PaymentMode { get; set; }
        string? Remarks { get; set; }
        decimal? Latitude { get; set; }
        decimal? Longitude { get; set; }
    }
}
