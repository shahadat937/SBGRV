using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.Party.Validators;
using SBGRV.Application.Features.Parties.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Parties.Handlers.Commands
{
    public class UpdatePartyCommandHandler : IRequestHandler<UpdatePartyCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdatePartyCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseCommandResponse> Handle(UpdatePartyCommand request, CancellationToken cancellationToken)
        {
            // ✅ Validate DTO
            var validator = new UpdatePartyDtoValidator();
            var validationResult = await validator.ValidateAsync(request.PartyDto, cancellationToken);

            if (!validationResult.IsValid)
            {
                return CommandResponseFactory.Failure(
                    "Party update failed.",
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()
                );
            }

            // ✅ Check if Party exists
            var existingParty = await _unitOfWork.Repository<Party>().Get(request.PartyDto.PartyId);
            if (existingParty == null)
            {
                return CommandResponseFactory.Failure($"Party with ID {request.PartyDto.PartyId} not found.");
            }

            // ✅ Map and Update
            _mapper.Map(request.PartyDto, existingParty);
            await _unitOfWork.Repository<Party>().Update(existingParty);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("Party updated successfully.", existingParty.PartyId);
        }
    }
}