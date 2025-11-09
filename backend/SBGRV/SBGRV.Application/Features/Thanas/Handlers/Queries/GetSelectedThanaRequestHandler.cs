using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.Features.Thanas.Requests.Queries;
using SBGRV.Domain;
using SBGRV.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Thanas.Handlers.Queries
{
    public class GetSelectedThanaRequestHandler : IRequestHandler<GetSelectedThanaListRequest, List<SelectedModel>>
    {
        private readonly ISBGRVRepository<Thana> _repository;
        private readonly IMapper _mapper;

        public GetSelectedThanaRequestHandler(ISBGRVRepository<Thana> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<SelectedModel>> Handle(GetSelectedThanaListRequest request, CancellationToken cancellationToken)
        {
            // Fetch all active Thanas
            var thanas = _repository.FilterWithInclude(x => x.IsActive).ToList();

            // Map to SelectedModel (Id, Name)
            var selectedList = thanas.Select(t => new SelectedModel
            {
                Id = t.Id,
                Name = t.Name
            }).ToList();

            return await Task.FromResult(selectedList);
        }
    }
}
