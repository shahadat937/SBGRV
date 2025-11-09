using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.CollectionOutstandingBalance;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Features.CollectionOutstandingBalances.Requests.Queries;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.CollectionOutstandingBalances.Handlers.Queries
{
    public class GetCollectionOutstandingBalanceByIdRequestHandler : IRequestHandler<GetCollectionOutstandingBalanceByIdRequest, CollectionOutstandingBalanceDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetCollectionOutstandingBalanceByIdRequestHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CollectionOutstandingBalanceDto> Handle(GetCollectionOutstandingBalanceByIdRequest request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<CollectionOutstandingBalance>()
                .FindOneAsync(x => x.Id == request.Id);

            if (entity == null)
                throw new NotFoundException(nameof(CollectionOutstandingBalance), request.Id);

            return _mapper.Map<CollectionOutstandingBalanceDto>(entity);
        }
    }
}
