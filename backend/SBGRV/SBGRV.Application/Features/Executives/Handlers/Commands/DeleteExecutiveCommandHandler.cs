using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.Features.Executives.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Executives.Handlers.Commands
{
    public class DeleteExecutiveCommandHandler : IRequestHandler<DeleteExecutiveCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteExecutiveCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseCommandResponse> Handle(DeleteExecutiveCommand request, CancellationToken cancellationToken)
        {
            // ✅ Check if Executive exists
            var executive = await _unitOfWork.Repository<Executive>().Get(request.ExecutiveId);
            if (executive == null)
            {
                return CommandResponseFactory.Failure($"Executive with ID {request.ExecutiveId} not found.");
            }

            // ✅ Delete and Save
            await _unitOfWork.Repository<Executive>().Delete(executive);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("Executive deleted successfully.", request.ExecutiveId);
        }
    }
}