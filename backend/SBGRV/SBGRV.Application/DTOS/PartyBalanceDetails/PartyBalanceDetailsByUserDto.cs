using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.PartyBalanceDetails
{

    public class PartyBalanceDetailsByUserDto
    {
        public int PartyBalanceId { get; set; }
        public int PartyBalanceDetailId { get; set; }
        public int? CollectionId { get; set; } // Nullable due to LEFT JOIN
        public string PartyName { get; set; }
        public string Location { get; set; } // Format: Division:District,Thana
        public string BusinesslineName { get; set; }
        public decimal OutstandingBalance { get; set; }
        public DateTime BalanceAsOfDate { get; set; }
        public decimal? CollectionAmount { get; set; } // Nullable due to LEFT JOIN
        public DateTime? CollectionDate { get; set; }   // Nullable due to LEFT JOIN
        public string CollectionStatus { get; set; }
    }

}
