using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.PartyBalanceDetails.Validators;
using SBGRV.Application.Features.PartyBalanceDetails.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.PartyBalanceDetails.Handlers.Commands
{
    public class CreatePartyBalanceDetailCommandHandler : IRequestHandler<CreatePartyBalanceDetailCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreatePartyBalanceDetailCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseCommandResponse> Handle(CreatePartyBalanceDetailCommand request, CancellationToken cancellationToken)
        {
            // ✅ Validate DTO
            var validator = new CreatePartyBalanceDetailDtoValidator();
            var validationResult = await validator.ValidateAsync(request.PartyBalanceDetailDto, cancellationToken);

            if (!validationResult.IsValid)
            {
                return CommandResponseFactory.Failure(
                    "PartyBalanceDetail creation failed.",
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()
                );
            }

            // ✅ Map and Save
            var entity = _mapper.Map<PartyBalanceDetail>(request.PartyBalanceDetailDto);
            entity = await _unitOfWork.Repository<PartyBalanceDetail>().Add(entity);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("PartyBalanceDetail created successfully.", entity.PartyBalanceDetailId);
        }
    }
}