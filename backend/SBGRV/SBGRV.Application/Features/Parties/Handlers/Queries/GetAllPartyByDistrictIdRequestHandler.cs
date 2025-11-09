using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.Party;
using SBGRV.Application.Features.Parties.Requests.Queries;
using SBGRV.Domain;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Parties.Handlers.Queries
{
    public class GetAllPartyByDistrictIdRequestHandler : IRequestHandler<GetAllPartyByDistrictIdRequest, List<PartyDto>>
    {
        private readonly ISBGRVRepository<Party> _partyRepository;
        private readonly IMapper _mapper;

        public GetAllPartyByDistrictIdRequestHandler(ISBGRVRepository<Party> partyRepository, IMapper mapper)
        {
            _partyRepository = partyRepository;
            _mapper = mapper;
        }

        public async Task<List<PartyDto>> Handle(GetAllPartyByDistrictIdRequest request, CancellationToken cancellationToken)
        {
            var parties = await _partyRepository.AsQueryable()
                .Include(p => p.District)
                    .ThenInclude(d => d.Division)
                .Include(p => p.Thana)
                .Include(p => p.Executive)
                .Where(p =>( p.DistrictId == request.DistrictId)&& p.IsActive == true)
                .ToListAsync(cancellationToken);

            // Return mapped DTO list (empty if no parties found)
            return _mapper.Map<List<PartyDto>>(parties);
        }
    }
}