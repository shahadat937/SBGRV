using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.District;
using SBGRV.Application.Features.Districts.Requests.Queries;
using SBGRV.Domain;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Districts.Handlers.Queries
{
    public class GetAllDistrictByDivisionIdRequestHandler : IRequestHandler<GetAllDistrictByDivisionIdRequest, List<DistrictDto>>
    {
        private readonly ISBGRVRepository<District> _districtRepository;
        private readonly IMapper _mapper;

        public GetAllDistrictByDivisionIdRequestHandler(ISBGRVRepository<District> districtRepository, IMapper mapper)
        {
            _districtRepository = districtRepository;
            _mapper = mapper;
        }

        public async Task<List<DistrictDto>> Handle(GetAllDistrictByDivisionIdRequest request, CancellationToken cancellationToken)
        {
            var districts = await _districtRepository.AsQueryable()
                .Include(d => d.Division) // Include Division for mapping DivisionName
                .Where(d => d.Division_Id == request.Division_Id && d.IsActive)
                .ToListAsync(cancellationToken);

            if (districts == null || !districts.Any())
            {
                return new List<DistrictDto>();
            }

            return _mapper.Map<List<DistrictDto>>(districts);
        }
    }
}