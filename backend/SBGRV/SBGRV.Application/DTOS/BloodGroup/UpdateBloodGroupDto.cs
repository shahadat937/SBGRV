using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.BloodGroup
{
    public class UpdateBloodGroupDto : IBloodGroupDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int? MenuPosition { get; set; }
        public bool IsActive { get; set; }
    }
}
