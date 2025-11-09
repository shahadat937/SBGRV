using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.Executive.Validators;
using SBGRV.Application.DTOS.Party.Validators;
using SBGRV.Application.Features.Executives.Requests.Commands;
using SBGRV.Application.Features.Parties.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Parties.Handlers.Commands
{
    public class CreatePartyCommandHandler : IRequestHandler<CreatePartyCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreatePartyCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseCommandResponse> Handle(CreatePartyCommand request, CancellationToken cancellationToken)
        {
            // ✅ Validate DTO
            var validator = new CreatePartyDtoValidator();
            var validationResult = await validator.ValidateAsync(request.PartyDto, cancellationToken);

            if (!validationResult.IsValid)
            {
                return CommandResponseFactory.Failure(
                    "Party creation failed.",
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()
                );
            }

            // ✅ Map and Save
            var Party = _mapper.Map<Party>(request.PartyDto);
            Party = await _unitOfWork.Repository<Party>().Add(Party);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("Party created successfully.", Party.PartyId);
        }
    }
}