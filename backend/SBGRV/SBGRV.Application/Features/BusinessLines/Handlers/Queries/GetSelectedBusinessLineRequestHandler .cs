using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.Features.BusinessLines.Requests.Queries;
using SBGRV.Domain;
using SBGRV.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.BusinessLines.Handlers.Queries
{
    public class GetSelectedBusinessLineRequestHandler:IRequestHandler<GetSelectedBusinessLineListRequest, List<SelectedModel>>
    {
        private readonly ISBGRVRepository<BusinessLine> _businessLineRepository;


        public GetSelectedBusinessLineRequestHandler(ISBGRVRepository<BusinessLine> BusinessLineRepository)
        {
            _businessLineRepository = BusinessLineRepository;
        }

        public async Task<List<SelectedModel>> Handle(GetSelectedBusinessLineListRequest request, CancellationToken cancellationToken)
        {
            ICollection<BusinessLine> businessLines = await _businessLineRepository.FilterAsync(x => (bool)x.IsActive);
            List<SelectedModel> selectModels = businessLines.Select(x => new SelectedModel
            {
                Id=x.BusinesslineId,
                Name = x.BusinesslineName
            }).ToList();
            return selectModels;
        }
    }
}
