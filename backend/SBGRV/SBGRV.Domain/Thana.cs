using SBGRV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Domain
{
    public class Thana : BaseDomainEntity
    {
        public int Id { get; set; }
        public int District_Id { get; set; }  // Foreign key to District
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; }

        // Navigation property
        public District District { get; set; } = null!;
    }
}
