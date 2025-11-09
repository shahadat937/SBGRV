using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.RecoveryCollection;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Features.RecoveryCollections.Requests.Queries;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.RecoveryCollections.Handlers.Queries
{
    public class GetPartyBalanceRecoveryByIdRequestHandler : IRequestHandler<GetPartyBalanceRecoveryCollectionByIdRequest, PartyBalanceRecoveryDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetPartyBalanceRecoveryByIdRequestHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PartyBalanceRecoveryDto> Handle(GetPartyBalanceRecoveryCollectionByIdRequest request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<PartyBalanceRecovery>()
                .FindOneAsync(x => x.CollectionId == request.CollectionId);

            if (entity == null)
                throw new NotFoundException(nameof(PartyBalanceRecovery), request.CollectionId);

            return _mapper.Map<PartyBalanceRecoveryDto>(entity);
        }
    }
}
