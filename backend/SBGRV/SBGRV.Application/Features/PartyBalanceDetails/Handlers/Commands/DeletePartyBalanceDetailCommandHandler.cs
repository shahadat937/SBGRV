using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Features.PartyBalanceDetails.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.PartyBalanceDetails.Handlers.Commands
{
    public class DeletePartyBalanceDetailCommandHandler : IRequestHandler<DeletePartyBalanceDetailCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeletePartyBalanceDetailCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseCommandResponse> Handle(DeletePartyBalanceDetailCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<PartyBalanceDetail>().Get(request.PartyBalanceDetailId);
            if (entity == null)
            {
                return CommandResponseFactory.Failure($"PartyBalanceDetail with ID {request.PartyBalanceDetailId} not found.");
            }

            await _unitOfWork.Repository<PartyBalanceDetail>().Delete(entity);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("PartyBalanceDetail deleted successfully.", request.PartyBalanceDetailId);
        }
    }
}