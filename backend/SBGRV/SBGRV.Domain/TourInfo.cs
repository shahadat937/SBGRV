using SBGRV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Domain
{
    public class TourInfo:BaseDomainEntity
    {
        public int TourId { get; set; }
        public int PartyBalanceDetailId { get; set; }
        public int? DistrictId { get; set; }
        public int? DivisionId { get; set; }
        public int? ThanaId { get; set; }
        public int? PartyId { get; set; }
        public DateTime? TourDate { get; set; }
        public string? AssignedUser { get; set; }
        public string? TourStatus { get; set; }
        public string? TourDetails { get; set; }

        // Navigation Property (Optional)
        public Party? Party { get; set; }
    }
}
