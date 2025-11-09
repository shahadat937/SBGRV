using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.Features.PartyBalances.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.PartyBalances.Handlers.Commands
{
    public class DeletePartyBalanceCommandHandler : IRequestHandler<DeletePartyBalanceCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeletePartyBalanceCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseCommandResponse> Handle(DeletePartyBalanceCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<PartyBalance>().Get(request.PartyBalanceId);

            if (entity == null)
            {
                return CommandResponseFactory.Failure("PartyBalance not found.");
            }

            await _unitOfWork.Repository<PartyBalance>().Delete(entity);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("PartyBalance deleted successfully", entity.PartyBalanceId);
        }
    }
}