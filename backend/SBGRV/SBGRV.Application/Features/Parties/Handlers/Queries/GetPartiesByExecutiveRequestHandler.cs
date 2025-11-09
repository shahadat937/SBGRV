using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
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
    public class GetPartiesByExecutiveRequestHandler : IRequestHandler<GetPartiesByExecutiveRequest, List<PartyDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetPartiesByExecutiveRequestHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<PartyDto>> Handle(GetPartiesByExecutiveRequest request, CancellationToken cancellationToken)
        {
            // Fetch parties including the Executive navigation property
            var parties = await _unitOfWork.Repository<Party>()
                .FilterWithInclude(p => p.ExecutiveId == request.ExecutiveId, "Executive")
                .ToListAsync(cancellationToken);

            // Map to DTO
            return _mapper.Map<List<PartyDto>>(parties);
        }
    }
}
