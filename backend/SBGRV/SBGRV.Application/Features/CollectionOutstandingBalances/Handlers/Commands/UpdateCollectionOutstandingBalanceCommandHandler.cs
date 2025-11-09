using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.Features.CollectionOutstandingBalances.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.CollectionOutstandingBalances.Handlers.Commands
{
    public class UpdateCollectionOutstandingBalanceCommandHandler : IRequestHandler<UpdateCollectionOutstandingBalanceCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateCollectionOutstandingBalanceCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseCommandResponse> Handle(UpdateCollectionOutstandingBalanceCommand request, CancellationToken cancellationToken)
        {
            var existingEntity = await _unitOfWork.Repository<CollectionOutstandingBalance>().Get(request.CollectionOutstandingBalanceDto.Id);

            if (existingEntity == null)
            {
                return CommandResponseFactory.Failure($"Collection Outstanding Balance with ID {request.CollectionOutstandingBalanceDto.Id} not found.");
            }

            _mapper.Map(request.CollectionOutstandingBalanceDto, existingEntity);
            await _unitOfWork.Repository<CollectionOutstandingBalance>().Update(existingEntity);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("Collection Outstanding Balance updated successfully.",existingEntity.Id);
        }
    }
}