using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.RecoveryCollection.Validators;
using SBGRV.Application.Features.RecoveryCollections.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.RecoveryCollections.Handlers.Commands
{
    public class UpdatePartyBalanceRecoveryCommandHandler : IRequestHandler<UpdatePartyBalanceRecoveryCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdatePartyBalanceRecoveryCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseCommandResponse> Handle(UpdatePartyBalanceRecoveryCommand request, CancellationToken cancellationToken)
        {
            // ✅ Validate DTO
            var validator = new UpdatePartyBalanceRecoveryDtoValidator();
            var validationResult = await validator.ValidateAsync(request.RecoveryCollectionDto, cancellationToken);

            if (!validationResult.IsValid)
            {
                return CommandResponseFactory.Failure(
                    "Validation failed",
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()
                );
            }

            // ✅ Fetch entity
            var partyBalanceRecovery = await _unitOfWork.Repository<PartyBalanceRecovery>()
                .Get(request.RecoveryCollectionDto.CollectionId);

            if (partyBalanceRecovery == null)
            {
                return CommandResponseFactory.Failure($"Recovery collection with ID {request.RecoveryCollectionDto.CollectionId} not found.");
            }

            // ✅ Map and update
            _mapper.Map(request.RecoveryCollectionDto, partyBalanceRecovery);
            await _unitOfWork.Repository<PartyBalanceRecovery>().Update(partyBalanceRecovery);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("Recovery collection updated successfully.", partyBalanceRecovery.CollectionId);
        }
    }
}