using SBGRV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Domain
{
    public class BloodGroup:BaseDomainEntity
    {
        public BloodGroup()
        {

        }
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int? MenuPosition { get; set; }
        public bool IsActive { get; set; }
    }
}
