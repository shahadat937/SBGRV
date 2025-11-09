using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.CollectionOutstandingBalance;
using SBGRV.Application.Features.CollectionOutstandingBalances.Requests.Queries;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.CollectionOutstandingBalances.Handlers.Queries
{
    public class GetCollectionOutstandingBalanceByPartyRequestHandler : IRequestHandler<GetCollectionOutstandingBalanceByPartyRequest, List<CollectionOutstandingBalanceDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetCollectionOutstandingBalanceByPartyRequestHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<CollectionOutstandingBalanceDto>> Handle(GetCollectionOutstandingBalanceByPartyRequest request, CancellationToken cancellationToken)
        {
            var items = await _unitOfWork.Repository<CollectionOutstandingBalance>()
                .Where(x => x.PartyId == request.PartyId)
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<CollectionOutstandingBalanceDto>>(items);
        }
    }
}
