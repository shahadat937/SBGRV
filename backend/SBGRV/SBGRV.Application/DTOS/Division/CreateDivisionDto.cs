using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.Division
{
    public class CreateDivisionDto : IDivisionDto
    {
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; }
    }

}
