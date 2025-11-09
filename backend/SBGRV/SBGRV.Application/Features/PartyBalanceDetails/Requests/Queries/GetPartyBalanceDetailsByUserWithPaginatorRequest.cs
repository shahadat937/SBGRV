using MediatR;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.DTOS.PartyBalanceDetails;
using SBGRV.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.PartyBalanceDetails.Requests.Queries
{
  

    public class GetPartyBalanceDetailsByUserWithPaginatorRequest : IRequest<PagedResult<PartyBalanceDetailsByUserDto>>
    {
        public string CreatedBy { get; set; } // User ID to filter by CreatedBy
        public QueryParams QueryParams { get; set; } // Pagination and search parameters
    }

}
