using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.Thana
{
    public interface IThanaDto
    {
        int District_Id { get; set; }
        string Name { get; set; }
        bool IsActive { get; set; }
    }
}
