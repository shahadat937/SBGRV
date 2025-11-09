using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.TourInfo
{
    public interface ITourPlanDto
    {
        int? DistrictId { get; set; }
        int? PartyBalanceDetailId { get; set; }
        int? DivisionId { get; set; }
        int? ThanaId { get; set; }
        int? PartyId { get; set; }
        DateTime? TourDate { get; set; }
        string? AssignedUser { get; set; }
        string? TourStatus { get; set; }
        string? TourDetails { get; set; }
    }
}
