using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.Features.Executives.Requests.Queries;
using SBGRV.Domain;
using SBGRV.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Executives.Handlers.Queries
{
    // Handler to get selected Executives (for dropdowns)
    public class GetSelectedExecutiveListRequestHandler : IRequestHandler<GetSelectedExecutiveListRequest, List<SelectedModel>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetSelectedExecutiveListRequestHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<SelectedModel>> Handle(GetSelectedExecutiveListRequest request, CancellationToken cancellationToken)
        {
            var executives = await _unitOfWork.Repository<Executive>().GetAll();
            return executives
                .Where(x => x.IsActive == true)
                .Select(x => new SelectedModel
                {
                    Id = x.ExecutiveId,
                    Name = x.ExecutiveName
                })
                .ToList();
        }
    }
}
