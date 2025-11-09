using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Features.Districts.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Districts.Handlers.Commands
{
    public class DeleteDistrictCommandHandler : IRequestHandler<DeleteDistrictCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteDistrictCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseCommandResponse> Handle(DeleteDistrictCommand request, CancellationToken cancellationToken)
        {
            var district = await _unitOfWork.Repository<District>().Get(request.Id);

            if (district == null)
                throw new NotFoundException(nameof(District), request.Id);

            await _unitOfWork.Repository<District>().Delete(district);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("District deleted successfully.", district.Id);
        }
    }
}