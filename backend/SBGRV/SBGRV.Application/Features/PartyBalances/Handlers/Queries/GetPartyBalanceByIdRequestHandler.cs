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
    public class GetPartyBalanceByIdRequestHandler : IRequestHandler<GetPartyBalanceByIdRequest, PartyBalanceDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;


        public GetPartyBalanceByIdRequestHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
          
        }

        public async Task<PartyBalanceDto> Handle(GetPartyBalanceByIdRequest request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<PartyBalance>().Get(request.PartyBalanceId);

            if (entity == null)
            {             
                return null;
            }
            return _mapper.Map<PartyBalanceDto>(entity);
        }
    }
}
