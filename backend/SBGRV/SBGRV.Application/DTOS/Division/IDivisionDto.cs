using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.Division
{
    public interface IDivisionDto
    {
        string Name { get; set; }
        bool IsActive { get; set; }
    }
}
