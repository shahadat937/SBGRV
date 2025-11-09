using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.Features.CollectionOutstandingBalances.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.CollectionOutstandingBalances.Handlers.Commands
{
    public class DeleteCollectionOutstandingBalanceCommandHandler : IRequestHandler<DeleteCollectionOutstandingBalanceCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteCollectionOutstandingBalanceCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseCommandResponse> Handle(DeleteCollectionOutstandingBalanceCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<CollectionOutstandingBalance>().Get(request.Id);

            if (entity == null)
            {
                return CommandResponseFactory.Failure($"Collection Outstanding Balance with ID {request.Id} not found.");
            }

            await _unitOfWork.Repository<CollectionOutstandingBalance>().Delete(entity);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("Collection Outstanding Balance deleted successfully.",request.Id);
        }
    }
}
