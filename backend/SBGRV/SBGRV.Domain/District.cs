using SBGRV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Domain
{
    public class District : BaseDomainEntity
    {
        public int Id { get; set; }
        public int Division_Id { get; set; }
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; }

        // Navigation Property
        public virtual Division? Division { get; set; }
        public ICollection<Thana> Districts { get; set; } = new List<Thana>();
    }
}
