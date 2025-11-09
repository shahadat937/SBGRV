using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.RecoveryCollection
{
    public class UpdatePartyBalanceRecoveryDto : IPartyBalanceRecoveryDto
    {
        public int CollectionId { get; set; }
        public int? PartyBalanceDetailId { get; set; }
        public DateTime? CollectionDate { get; set; }
        public decimal? CollectionAmount { get; set; }
        public string? CollectionStatus { get; set; }
        public string? PaymentMode { get; set; }
        public string? Remarks { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
    }
}
