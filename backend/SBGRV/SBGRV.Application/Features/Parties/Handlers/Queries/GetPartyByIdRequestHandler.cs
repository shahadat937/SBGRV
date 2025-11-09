using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.Party;
using SBGRV.Application.Features.Parties.Requests.Queries;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Parties.Handlers.Queries
{
    public class GetPartyByIdRequestHandler : IRequestHandler<GetPartyByIdRequest, PartyDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetPartyByIdRequestHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PartyDto> Handle(GetPartyByIdRequest request, CancellationToken cancellationToken)
        {
            var party = await _unitOfWork.Repository<Party>().Get(request.Id);
            return _mapper.Map<PartyDto>(party);
        }
    }
}
