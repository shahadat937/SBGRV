
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.Features.RecoveryCollections.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.RecoveryCollections.Handlers.Commands
{
    public class DeletePartyBalanceRecoveryCommandHandler : IRequestHandler<DeletePartyBalanceRecoveryCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeletePartyBalanceRecoveryCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseCommandResponse> Handle(DeletePartyBalanceRecoveryCommand request, CancellationToken cancellationToken)
        {
            var partyBalanceRecovery = await _unitOfWork.Repository<PartyBalanceRecovery>().Get(request.CollectionId);

            if (partyBalanceRecovery == null)
            {
                return CommandResponseFactory.Failure($"Recovery collection with ID {request.CollectionId} not found.");
            }

            await _unitOfWork.Repository<PartyBalanceRecovery>().Delete(partyBalanceRecovery);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("Recovery collection deleted successfully.", request.CollectionId);
        }
    }
}
