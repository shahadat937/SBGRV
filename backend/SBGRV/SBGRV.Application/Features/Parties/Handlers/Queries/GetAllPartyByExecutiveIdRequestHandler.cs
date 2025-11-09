using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.Party;
using SBGRV.Application.Features.Parties.Requests.Queries;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Parties.Handlers.Queries
{
    public class GetAllPartyByExecutiveIdRequestHandler : IRequestHandler<GetAllPartyByExecutiveIdRequest, List<PartyDto>>
    {
        private readonly ISBGRVRepository<Party> _partyRepository;
        private readonly IMapper _mapper;
   

        public GetAllPartyByExecutiveIdRequestHandler(
            ISBGRVRepository<Party> partyRepository,
            IMapper mapper)
        {
            _partyRepository = partyRepository;
            _mapper = mapper;
          
        }

        public async Task<List<PartyDto>> Handle(GetAllPartyByExecutiveIdRequest request, CancellationToken cancellationToken)
        {
           

            var parties = await _partyRepository.AsQueryable()
                .Include(p => p.Thana)
                .Include(p => p.District)
                    .ThenInclude(d => d.Division)
                .Include(p => p.Executive)
                .Where(p => p.ExecutiveId == request.ExecutiveId &&p.IsActive==true)
                .ToListAsync(cancellationToken);

            if (parties == null || !parties.Any())
            {
              
                return new List<PartyDto>();
            }

            var result = _mapper.Map<List<PartyDto>>(parties);

           

            return result;
        }
    }
}
