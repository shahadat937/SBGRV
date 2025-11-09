using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.Features.Districts.Requests.Queries;
using SBGRV.Domain;
using SBGRV.Shared.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Districts.Handlers.Queries
{
    public class GetSelectedDistrictRequestHandler : IRequestHandler<GetSelectedDistrictRequest, List<SelectedModel>>
    {
        private readonly ISBGRVRepository<District> _repository;

        public GetSelectedDistrictRequestHandler(ISBGRVRepository<District> repository)
        {
            _repository = repository;
        }

        public async Task<List<SelectedModel>> Handle(GetSelectedDistrictRequest request, CancellationToken cancellationToken)
        {
            var districts = await _repository.FilterAsync(x => x.IsActive);

            var selectList = districts
                .Select(x => new SelectedModel
                {
                    Id = x.Id,
                    Name = x.Name
                })
                .ToList();

            return selectList;
        }
    }
}
