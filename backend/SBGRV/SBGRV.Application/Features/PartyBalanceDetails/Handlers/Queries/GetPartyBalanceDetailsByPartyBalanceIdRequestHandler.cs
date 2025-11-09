using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.PartyBalanceDetails;
using SBGRV.Application.Features.PartyBalanceDetails.Requests.Queries;
using SBGRV.Domain;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.PartyBalanceDetails.Handlers.Queries
{
    public class GetPartyBalanceDetailsByPartyBalanceIdRequestHandler
          : IRequestHandler<GetPartyBalanceDetailsByPartyBalanceIdRequest, List<PartyBalanceDetailDto>>
    {
        private readonly ISBGRVRepository<PartyBalanceDetail> _repository;
        private readonly IMapper _mapper;

        public GetPartyBalanceDetailsByPartyBalanceIdRequestHandler(
            ISBGRVRepository<PartyBalanceDetail> repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<PartyBalanceDetailDto>> Handle(
            GetPartyBalanceDetailsByPartyBalanceIdRequest request,
            CancellationToken cancellationToken)
        {
            var details = await _repository.FilterAsync(x => x.PartyBalanceId == request.PartyBalanceId);

            if (details == null || !details.Any())
            {
                return new List<PartyBalanceDetailDto>();
            }

            return _mapper.Map<List<PartyBalanceDetailDto>>(details);
        }
    }
}