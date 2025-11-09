using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.Features.Parties.Requests.Queries;
using SBGRV.Domain;
using SBGRV.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Parties.Handlers.Queries
{
    public class GetSelectedPartyListRequestHandler : IRequestHandler<GetSelectedPartyListRequest, List<SelectedModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetSelectedPartyListRequestHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<SelectedModel>> Handle(GetSelectedPartyListRequest request, CancellationToken cancellationToken)
        {
            var parties = await _unitOfWork.Repository<Party>().GetAll();

            return parties
                .Where(p => p.IsActive == true)
                .Select(p => new SelectedModel
                {
                    Id = p.PartyId,
                    Name = p.PartyName!
                })
                .ToList();
        }
    }
}
