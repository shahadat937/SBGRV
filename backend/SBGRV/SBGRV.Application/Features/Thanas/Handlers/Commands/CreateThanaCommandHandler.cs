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
    public class CreateThanaCommandHandler : IRequestHandler<CreateThanaCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateThanaCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseCommandResponse> Handle(CreateThanaCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateThanaDtoValidator();
            var validationResult = await validator.ValidateAsync(request.ThanaDto);

            if (!validationResult.IsValid)
            {
                return CommandResponseFactory.Failure(
                    "Thana creation failed.",
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()
                );
            }

            var thana = _mapper.Map<Thana>(request.ThanaDto);

            thana = await _unitOfWork.Repository<Thana>().Add(thana);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("Thana created successfully.", thana.Id);
        }
    }
}