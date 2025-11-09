using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.Thana;
using SBGRV.Application.Features.Thanas.Requests.Queries;
using SBGRV.Domain;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Thanas.Handlers.Queries
{
    public class GetAllThanaByDistrictIdRequestHandler : IRequestHandler<GetAllThanaByDistrictIdRequest, List<ThanaDto>>
    {
        private readonly ISBGRVRepository<Thana> _thanaRepository;
        private readonly IMapper _mapper;

        public GetAllThanaByDistrictIdRequestHandler(ISBGRVRepository<Thana> thanaRepository, IMapper mapper)
        {
            _thanaRepository = thanaRepository;
            _mapper = mapper;
        }

        public async Task<List<ThanaDto>> Handle(GetAllThanaByDistrictIdRequest request, CancellationToken cancellationToken)
        {
            var thanas = await _thanaRepository
                .AsQueryable()
                .Include(t => t.District)
                .ThenInclude(d => d.Division)
                .Where(t => t.District_Id == request.DistrictId && t.IsActive)
                .ToListAsync(cancellationToken);

            // AutoMapper will map DistrictName and DivisionName
            return _mapper.Map<List<ThanaDto>>(thanas);
        }
    }
}