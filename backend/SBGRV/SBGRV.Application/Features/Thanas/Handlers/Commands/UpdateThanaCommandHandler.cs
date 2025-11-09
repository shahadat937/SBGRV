using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.Thana.Validators;
using SBGRV.Application.Features.Thanas.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Thanas.Handlers.Commands
{
    public class UpdateThanaCommandHandler : IRequestHandler<UpdateThanaCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateThanaCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseCommandResponse> Handle(UpdateThanaCommand request, CancellationToken cancellationToken)
        {
            // ✅ Validate DTO
            var validator = new UpdateThanaDtoValidator();
            var validationResult = await validator.ValidateAsync(request.ThanaDto, cancellationToken);

            if (!validationResult.IsValid)
            {
                return CommandResponseFactory.Failure(
                    "Thana update failed.",
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()
                );
            }

            // ✅ Check if Thana exists
            var thana = await _unitOfWork.Repository<Thana>().Get(request.ThanaDto.Id);
            if (thana == null)
            {
                return CommandResponseFactory.Failure("Thana not found.");
            }

            // ✅ Map and Update
            _mapper.Map(request.ThanaDto, thana);
            await _unitOfWork.Repository<Thana>().Update(thana);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("Thana updated successfully.", thana.Id);
        }
    }
}