using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.Party
{
    public interface IPartyDto
    {
        string? PartyName { get; set; }
        string? PartyAddress { get; set; }
        int? DistrictId { get; set; }
        int? DivisionId { get; set; }
        int? ThanaId { get; set; }
        string? AreaName { get; set; }
        string? ContactNo { get; set; }
       
        string? AlternativeContactNo { get; set; }
        string? EmailAddress { get; set; }
        bool? IsActive { get; set; }
        int ExecutiveId { get; set; }
    }
}
