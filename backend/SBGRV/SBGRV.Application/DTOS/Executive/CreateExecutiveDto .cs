using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.Executive
{
    public class CreateExecutiveDto : IExecutiveDto
    {
    
        public string? ExecutiveName { get; set; }
        public string? Designation { get; set; }
        public string? PFNumber { get; set; }
        public string? PhoneNo { get; set; }
        public string? EmailAddress { get; set; }
        public bool? IsActive { get; set; }
    }
}
