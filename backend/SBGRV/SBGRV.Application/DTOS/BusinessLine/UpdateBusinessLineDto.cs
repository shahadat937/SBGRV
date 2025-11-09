using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.BusinessLine
{
    public class UpdateBusinessLineDto : IBusinessLineDto
    {
        public int BusinesslineId { get; set; }          // Required for update
        public string? BusinesslineName { get; set; }    // From interface
        public bool IsActive { get; set; }               // Update status if needed
    }
}
