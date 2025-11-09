using SBGRV.Application.DTOS.Executive;
using SBGRV.Application.DTOS.TourInfo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.Party
{
    public class PartyDto : IPartyDto
    {
        public int PartyId { get; set; }
        public string? PartyName { get; set; }
        public string? PartyAddress { get; set; }
        public int? DistrictId { get; set; }
        public int? DivisionId { get; set; }
        public int? ThanaId { get; set; }
        public string? AreaName { get; set; }
        public string? ContactNo { get; set; }
        public string? AlternativeContactNo { get; set; }
        public string? EmailAddress { get; set; }
        public bool? IsActive { get; set; }
        public int ExecutiveId { get; set; }

        public string? TourStatus { get; set; }
        public string? TourDetails { get; set; }
        public DateTime? TourDate { get; set; }

        public string? ExecutiveName { get; set; }
        public string? DivisionName { get; set; }
        public string? DistrictName { get; set; }
        public string? ThanaName { get; set; }

        public List<TourPlanDto> Tours { get; set; }
    }
}
