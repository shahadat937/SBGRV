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
    public class GetPartyBalanceDetailsByBusinessLineIdRequestHandler
         : IRequestHandler<GetPartyBalanceDetailsByBusinessLineIdRequest, List<PartyBalanceDetailDto>>
    {
        private readonly ISBGRVRepository<PartyBalanceDetail> _repository;
        private readonly IMapper _mapper;

        public GetPartyBalanceDetailsByBusinessLineIdRequestHandler(
            ISBGRVRepository<PartyBalanceDetail> repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<PartyBalanceDetailDto>> Handle(
            GetPartyBalanceDetailsByBusinessLineIdRequest request,
            CancellationToken cancellationToken)
        {
            var details = await _repository.FilterAsync(d =>
                d.BusinessLineId == request.BusinessLineId);

            if (details == null || !details.Any())
            {
                return new List<PartyBalanceDetailDto>();
            }

            return _mapper.Map<List<PartyBalanceDetailDto>>(details);
        }
    }
}