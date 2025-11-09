using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.District
{
    public interface IDistrictDto
    {
        public int Division_Id { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
    }
}
