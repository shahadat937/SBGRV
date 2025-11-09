using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.Party;
using SBGRV.Application.Features.TourInfos.Requests.Queries;
using SBGRV.Domain;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.TourInfos.Handlers.Queries
{
    public class GetMyAssignedPartiesRequestHandler : IRequestHandler<GetMyAssignedPartiesRequest, List<PartyDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetMyAssignedPartiesRequestHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        
        public async Task<List<PartyDto>> Handle(GetMyAssignedPartiesRequest request, CancellationToken cancellationToken)
        {
            var tours = await _unitOfWork.Repository<TourInfo>()
                .AsQueryable()
                .Where(t => t.AssignedUser == request.AssignedUser && t.PartyId != null)
                .Include(t => t.Party)
                    .ThenInclude(p => p.Executive)
                .Include(t => t.Party.Thana)
                .Include(t => t.Party.District)
                    .ThenInclude(d => d.Division)
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<PartyDto>>(tours);
        }
    }
}