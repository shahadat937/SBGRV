using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.Features.RecoveryCollections.Requests.Queries;
using SBGRV.Domain;
using SBGRV.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.RecoveryCollections.Handlers.Queries
{
    public class GetSelectedPartyBalanceRecoveryListRequestHandler : IRequestHandler<GetSelectedPartyBalanceRecoveryListRequest, List<SelectedModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetSelectedPartyBalanceRecoveryListRequestHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<SelectedModel>> Handle(GetSelectedPartyBalanceRecoveryListRequest request, CancellationToken cancellationToken)
        {
            var collections = await _unitOfWork.Repository<PartyBalanceRecovery>().GetAll();

            return collections
                .Select(x => new SelectedModel
                {
                    Id = x.CollectionId,
                    Name = x.Remarks ?? $"Collection {x.CollectionId}"
                })
                .ToList();
        }
    }
}
