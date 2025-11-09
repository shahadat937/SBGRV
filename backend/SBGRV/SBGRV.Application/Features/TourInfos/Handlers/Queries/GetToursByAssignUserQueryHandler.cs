using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.Party;
using SBGRV.Application.Features.TourInfos.Requests.Queries;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.TourInfos.Handlers.Queries
{
    public class GetToursByAssignUserQueryHandler : IRequestHandler<GetToursByAssignUserQuery, List<PartyDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetToursByAssignUserQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<PartyDto>> Handle(GetToursByAssignUserQuery request, CancellationToken cancellationToken)
        {
            // Fetch tours including all navigation properties
            var tours = await _unitOfWork.Repository<TourInfo>()
      .AsQueryable()
      .Where(t => t.AssignedUser == request.AssignUserId)
      .Include(t => t.Party)
          .ThenInclude(p => p.Executive)
      .Include(t => t.Party.Thana)
      .Include(t => t.Party.District)
          .ThenInclude(d => d.Division)
      .ToListAsync(cancellationToken);

            var result = tours
                .Select(t => new PartyDto
                {
                    PartyId = t.Party?.PartyId ?? 0,
                    PartyName = t.Party?.PartyName,
                    PartyAddress = t.Party?.PartyAddress,
                    DistrictId = t.Party?.DistrictId,
                    DivisionId = t.Party?.DivisionId,
                    ThanaId = t.Party?.ThanaId,
                    AreaName = t.Party?.AreaName,
                    ContactNo = t.Party?.ContactNo,
                    AlternativeContactNo = t.Party?.AlternativeContactNo,
                    EmailAddress = t.Party?.EmailAddress,
                    IsActive = t.Party?.IsActive,
                    //ExecutiveId = t.Party?.ExecutiveId,
                    DivisionName = t.Party?.District?.Division?.Name,
                    DistrictName = t.Party?.District?.Name,
                    ThanaName = t.Party?.Thana?.Name,
                    ExecutiveName = t.Party?.Executive?.ExecutiveName,
                    TourDate = t.TourDate,
                    TourStatus = t.TourStatus,
                    TourDetails = t.TourDetails
                })
                .ToList();

            return result;

        }
    }
}
