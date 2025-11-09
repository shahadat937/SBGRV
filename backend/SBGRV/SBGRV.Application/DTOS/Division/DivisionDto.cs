using SBGRV.Application.DTOS.District;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.Division
{
    public class DivisionDto : IDivisionDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; }

        // 👇 Include Districts
        public List<DistrictDto> Districts { get; set; }
    }
}
