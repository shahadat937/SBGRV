using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.Executive
{
    public interface IExecutiveDto
    {
        string? ExecutiveName { get; set; }
        string? Designation { get; set; }
        string? PFNumber { get; set; }
        string? PhoneNo { get; set; }
        string? EmailAddress { get; set; }
        bool? IsActive { get; set; }
    }
}
