using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.RecoveryCollection;
using SBGRV.Application.Features.RecoveryCollections.Requests.Queries;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.RecoveryCollections.Handlers.Queries
{
    public class GetPartyBalanceRecoveryByBalanceIdRequestHandler : IRequestHandler<GetPartyBalanceRecoveryByBalanceIdRequest, List<PartyBalanceRecoveryDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetPartyBalanceRecoveryByBalanceIdRequestHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<PartyBalanceRecoveryDto>> Handle(GetPartyBalanceRecoveryByBalanceIdRequest request, CancellationToken cancellationToken)
        {
            // Fetch collections with any related entities if needed
            var collections = await _unitOfWork.Repository<PartyBalanceRecovery>()
                .FilterWithInclude(c => c.PartyBalanceDetailId == request.CollectionBalanceId)
                .ToListAsync(cancellationToken);

            // Map to DTO
            return _mapper.Map<List<PartyBalanceRecoveryDto>>(collections);
        }
    }
}
