using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.PartyBalance;
using SBGRV.Application.Features.PartyBalances.Requests.Queries;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.PartyBalances.Handlers.Queries
{
    public class GetAllPartyBalancesRequestHandler : IRequestHandler<GetAllPartyBalancesRequest, List<PartyBalanceDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GetAllPartyBalancesRequestHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
          
        }

        public async Task<List<PartyBalanceDto>> Handle(GetAllPartyBalancesRequest request, CancellationToken cancellationToken)
        {
            var partyBalances = await _unitOfWork.Repository<PartyBalance>().GetAll();
         

            return _mapper.Map<List<PartyBalanceDto>>(partyBalances);
        }
    }
}
