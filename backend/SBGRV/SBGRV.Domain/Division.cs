using SBGRV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Domain
{
    public class Division:BaseDomainEntity
    {
        public int Id { get; set; }  
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; }
        // Navigation property
        public ICollection<District> Districts { get; set; } = new List<District>();
    }
}
