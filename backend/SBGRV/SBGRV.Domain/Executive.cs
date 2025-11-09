using SBGRV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Domain
{
    public class Executive : BaseDomainEntity
    {
        public int ExecutiveId { get; set; }
        public string? ExecutiveName { get; set; }
        public string? Designation { get; set; }
        public string? PFNumber { get; set; }
        public string? PhoneNo { get; set; }
        public string? EmailAddress { get; set; }
        public bool? IsActive { get; set; }


        // Navigation property for one-to-many relationship
        public virtual ICollection<Party> Parties { get; set; } = new List<Party>();
        public virtual ICollection<CollectionOutstandingBalance> CollectionOutstandingBalances { get; set; } = new List<CollectionOutstandingBalance>();

    }
}
