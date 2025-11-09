using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.BusinessLine
{
    public class CreateBusinessLineDto : IBusinessLineDto
    {
        public string? BusinesslineName { get; set; }
        public bool IsActive { get; set; } = true;  // Default active when created
    }
}
