using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.Features.Divisions.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Divisions.Handlers.Commands
{
    public class DeleteDivisionCommandHandler : IRequestHandler<DeleteDivisionCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DeleteDivisionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseCommandResponse> Handle(DeleteDivisionCommand request, CancellationToken cancellationToken)
        {
            var division = await _unitOfWork.Repository<Division>().Get(request.Id);

            if (division == null)
            {
                return CommandResponseFactory.Failure("Division not found.");
            }

            await _unitOfWork.Repository<Division>().Delete(division);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("Division deleted successfully.", division.Id);
        }
    }
}