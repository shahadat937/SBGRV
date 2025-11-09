using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.Features.Parties.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Parties.Handlers.Commands
{
    public class DeletePartyCommandHandler : IRequestHandler<DeletePartyCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeletePartyCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseCommandResponse> Handle(DeletePartyCommand request, CancellationToken cancellationToken)
        {
            // ✅ Check if Party exists
            var party = await _unitOfWork.Repository<Party>().Get(request.PartyId);
            if (party == null)
            {
                return CommandResponseFactory.Failure($"Party with ID {request.PartyId} not found.");
            }

            // ✅ Delete and Save
            await _unitOfWork.Repository<Party>().Delete(party);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("Party deleted successfully.", request.PartyId);
        }
    }
}