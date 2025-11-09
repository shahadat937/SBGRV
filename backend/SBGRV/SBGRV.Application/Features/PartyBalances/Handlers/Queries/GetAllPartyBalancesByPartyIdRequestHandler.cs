using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.PartyBalance;
using SBGRV.Application.Features.PartyBalances.Requests.Queries;
using SBGRV.Domain;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.PartyBalances.Handlers.Queries
{
    public class GetAllPartyBalancesByPartyIdRequestHandler : IRequestHandler<GetAllPartyBalancesByPartyIdRequest, List<PartyBalanceDto>>
    {
        private readonly ISBGRVRepository<PartyBalance> _repository;
        private readonly IMapper _mapper;

        public GetAllPartyBalancesByPartyIdRequestHandler(ISBGRVRepository<PartyBalance> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<PartyBalanceDto>> Handle(GetAllPartyBalancesByPartyIdRequest request, CancellationToken cancellationToken)
        {
            var balances = await _repository.FilterAsync(x => x.PartyId == request.PartyId);

            if (balances == null || !balances.Any())
            {
                return new List<PartyBalanceDto>();
            }

            return _mapper.Map<List<PartyBalanceDto>>(balances);
        }
    }
}