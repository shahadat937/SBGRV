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
    public class UpdateExecutiveCommandHandler : IRequestHandler<UpdateExecutiveCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateExecutiveCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseCommandResponse> Handle(UpdateExecutiveCommand request, CancellationToken cancellationToken)
        {
            // ✅ Validate DTO
            var validator = new UpdateExecutiveDtoValidator();
            var validationResult = await validator.ValidateAsync(request.ExecutiveDto, cancellationToken);

            if (!validationResult.IsValid)
            {
                return CommandResponseFactory.Failure(
                    "Executive update failed.",
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()
                );
            }

            // ✅ Check if Executive exists
            var executive = await _unitOfWork.Repository<Executive>().Get(request.ExecutiveDto.ExecutiveId);
            if (executive == null)
            {
                return CommandResponseFactory.Failure($"Executive with ID {request.ExecutiveDto.ExecutiveId} not found.");
            }

            // ✅ Map and Update
            _mapper.Map(request.ExecutiveDto, executive);
            await _unitOfWork.Repository<Executive>().Update(executive);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("Executive updated successfully.", executive.ExecutiveId);
        }
    }
}