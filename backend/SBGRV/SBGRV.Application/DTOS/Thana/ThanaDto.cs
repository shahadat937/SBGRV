using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.Thana
{
    public class ThanaDto : IThanaDto
    {
        public int Id { get; set; }
        public int District_Id { get; set; }
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; }

        public string DistrictName { get; set; } = null!;
        public string DivisionName { get; set; } = null!;
    }
}
