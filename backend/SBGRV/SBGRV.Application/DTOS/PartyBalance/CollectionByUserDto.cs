using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.PartyBalance
{

    public class CollectionByUserDto
    {

        public int PartyBalanceId { get; set; }
        public int PartyBalanceDetailId { get; set; }
        public int? CollectionId { get; set; }
        public int PartyId { get; set; }
        public string PartyName { get; set; }
        public string Location { get; set; }
        public int BusinessLineId { get; set; }
        public string BusinessLineName { get; set; }
        public decimal OutstandingBalance { get; set; }
        public decimal Balance { get; set; }
        public DateTime? BalanceAsOfDate { get; set; }
        public decimal? CollectionAmount { get; set; }
        public DateTime? CollectionDate { get; set; }
        public string CollectionStatus { get; set; }
        public DateTime? TourDate { get; set; }

    }

}
