using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.District
{
    public class UpdateDistrictDto : IDistrictDto
    {
        public int Id { get; set; }
        public int Division_Id { get; set; }
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}
