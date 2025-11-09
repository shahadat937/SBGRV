using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.Executive.Validators;
using SBGRV.Application.Features.Executives.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Executives.Handlers.Commands
{
    public class CreateExecutiveCommandHandler : IRequestHandler<CreateExecutiveCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateExecutiveCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseCommandResponse> Handle(CreateExecutiveCommand request, CancellationToken cancellationToken)
        {
            // ✅ Validate DTO
            var validator = new CreateExecutiveDtoValidator();
            var validationResult = await validator.ValidateAsync(request.ExecutiveDto, cancellationToken);

            if (!validationResult.IsValid)
            {
                return CommandResponseFactory.Failure(
                    "Executive creation failed.",
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()
                );
            }

            // ✅ Map and Save
            var executive = _mapper.Map<Executive>(request.ExecutiveDto);
            executive = await _unitOfWork.Repository<Executive>().Add(executive);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("Executive created successfully.", executive.ExecutiveId);
        }
    }
}