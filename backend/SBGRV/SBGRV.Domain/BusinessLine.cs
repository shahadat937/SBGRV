using SBGRV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Domain
{
    public class BusinessLine : BaseDomainEntity
    {
        public int BusinesslineId { get; set; }         
        public string? BusinesslineName { get; set; }  
        public bool? IsActive { get; set; }            
    }
}
