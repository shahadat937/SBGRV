using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.Executive;
using SBGRV.Application.Features.Executives.Requests.Queries;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Executives.Handlers.Queries
{
    public class GetExecutiveWithPartiesHandler : IRequestHandler<GetExecutiveWithPartiesRequest, ExecutiveDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetExecutiveWithPartiesHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ExecutiveDto> Handle(GetExecutiveWithPartiesRequest request, CancellationToken cancellationToken)
        {
            // Fetch executive including all related parties
            var executive = await _unitOfWork.Repository<Executive>()
                .AsQueryable()
                .Include(e => e.Parties)  // Load all parties
                .FirstOrDefaultAsync(e => e.ExecutiveId == request.ExecutiveId, cancellationToken);

            if (executive == null)
                return null!; // or throw exception if needed

            // Map to DTO
            return _mapper.Map<ExecutiveDto>(executive);
        }
    }
}
