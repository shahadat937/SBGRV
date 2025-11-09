using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.BusinessLine.Validators;
using SBGRV.Application.Features.BusinessLines.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.BusinessLines.Handlers.Commands
{
    public class CreateBusinessLineCommandHandler : IRequestHandler<CreateBusinessLineCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateBusinessLineCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseCommandResponse> Handle(CreateBusinessLineCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateBusinessLineDtoValidator();
            var validationResult = await validator.ValidateAsync(request.BusinessLineDto);

            if (!validationResult.IsValid)
            {
                return CommandResponseFactory.Failure("BusinessLine creation faild.", validationResult.Errors.Select(e => e.ErrorMessage).ToList());
            }


            var businessLine = _mapper.Map<BusinessLine>(request.BusinessLineDto);
            businessLine = await _unitOfWork.Repository<BusinessLine>().Add(businessLine);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("BusinessLine created successfully.", businessLine.BusinesslineId);
        }
    }
}
