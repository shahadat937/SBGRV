using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.District;
using SBGRV.Application.DTOS.Division;
using SBGRV.Application.Features.Divisions.Requests.Queries;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Divisions.Handlers.Queries
{
    public class GetAllDivisionsWithDistrictsRequestHandler
         : IRequestHandler<GetAllDivisionsWithDistrictsRequest, List<DivisionDto>>
    {
        private readonly ISBGRVRepository<Division> _divisionRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllDivisionsWithDistrictsRequestHandler> _logger;

        public GetAllDivisionsWithDistrictsRequestHandler(
            ISBGRVRepository<Division> divisionRepository,
            IMapper mapper,
            ILogger<GetAllDivisionsWithDistrictsRequestHandler> logger)
        {
            _divisionRepository = divisionRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<DivisionDto>> Handle(
     GetAllDivisionsWithDistrictsRequest request,
     CancellationToken cancellationToken)
        {
            _logger.LogInformation("Fetching all active divisions with their active districts.");

            // Fetch only active divisions and their active districts from DB
            var divisions = await _divisionRepository
                .AsQueryable() // assuming your repository exposes IQueryable
                .Where(d => d.IsActive==true)
                .Include(d => d.Districts.Where(dist => dist.IsActive))
                .ToListAsync(cancellationToken);

            // Map to DTO
            var result = divisions.Select(d => new DivisionDto
            {
                Id = d.Id,
                Name = d.Name,
                Districts = _mapper.Map<List<DistrictDto>>(d.Districts)
            }).ToList();

            _logger.LogInformation("Fetched {Count} active divisions with their districts.", result.Count);

            return result;
        }
    }
}
