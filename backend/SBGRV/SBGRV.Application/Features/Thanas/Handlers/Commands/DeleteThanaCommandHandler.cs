using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.Features.Thanas.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Thanas.Handlers.Commands
{
    public class DeleteThanaCommandHandler : IRequestHandler<DeleteThanaCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteThanaCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseCommandResponse> Handle(DeleteThanaCommand request, CancellationToken cancellationToken)
        {
            var thana = await _unitOfWork.Repository<Thana>().Get(request.Id);

            if (thana == null)
            {
                return CommandResponseFactory.Failure("Thana not found.");
            }

            await _unitOfWork.Repository<Thana>().Delete(thana);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("Thana deleted successfully.", request.Id);
        }
    }
}