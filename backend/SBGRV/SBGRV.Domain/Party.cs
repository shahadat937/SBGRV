using SBGRV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Domain
{
    public class Party : BaseDomainEntity
    {
        public int PartyId { get; set; }
        public string? PartyName { get; set; }
        public string? PartyAddress { get; set; }
        public int? DistrictId { get; set; }
        public int? DivisionId { get; set; }
        public int? ThanaId { get; set; }
        public string? AreaName { get; set; }
        public string? ContactNo { get; set; }
        public string? AlternativeContactNo { get; set; }
        public string? EmailAddress { get; set; }
        public bool? IsActive { get; set; }
        public int ExecutiveId { get; set; }

        public virtual Executive Executive { get; set; } = null!;
        public virtual Division Division { get; set; } = null!;
        public virtual District District { get; set; } = null!;
        public virtual Thana Thana { get; set; } = null!;
        public virtual TourInfo TourInfo { get; set; } = null!;

        public virtual ICollection<CollectionOutstandingBalance> CollectionOutstandingBalances { get; set; } = new List<CollectionOutstandingBalance>();


    }
}
