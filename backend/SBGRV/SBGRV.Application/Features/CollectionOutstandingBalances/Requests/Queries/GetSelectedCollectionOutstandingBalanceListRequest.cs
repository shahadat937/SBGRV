using MediatR;
using SBGRV.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.CollectionOutstandingBalances.Requests.Queries
{
    public class GetSelectedCollectionOutstandingBalanceListRequest : IRequest<List<SelectedModel>>
    {
    }
}
