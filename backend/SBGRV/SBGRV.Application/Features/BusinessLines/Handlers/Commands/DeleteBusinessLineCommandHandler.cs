using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Features.BusinessLines.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.BusinessLines.Handlers.Commands
{
    public class DeleteBusinessLineCommandHandler : IRequestHandler<DeleteBusinessLineCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DeleteBusinessLineCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseCommandResponse> Handle(DeleteBusinessLineCommand request, CancellationToken cancellationToken)
        {
            var businessLine = await _unitOfWork.Repository<BusinessLine>().Get(request.BusinesslineId);

            if (businessLine == null)
            {
                throw new NotFoundException(nameof(BusinessLine), request.BusinesslineId);
            }

            await _unitOfWork.Repository<BusinessLine>().Delete(businessLine);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("Business Line deleted successfully.",businessLine.BusinesslineId);
        }
    }
}