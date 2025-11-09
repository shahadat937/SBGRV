using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.PartyBalanceDetails.Validators;
using SBGRV.Application.Features.PartyBalanceDetails.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.PartyBalanceDetails.Handlers.Commands
{
    public class UpdatePartyBalanceDetailCommandHandler : IRequestHandler<UpdatePartyBalanceDetailCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdatePartyBalanceDetailCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseCommandResponse> Handle(UpdatePartyBalanceDetailCommand request, CancellationToken cancellationToken)
        {
            // ✅ Validate DTO
            var validator = new UpdatePartyBalanceDetailDtoValidator();
            var validationResult = await validator.ValidateAsync(request.PartyBalanceDetailDto, cancellationToken);

            if (!validationResult.IsValid)
            {
                return CommandResponseFactory.Failure("Validation failed.", validationResult.Errors.Select(e => e.ErrorMessage).ToList());
            }

            // ✅ Fetch entity
            var entity = await _unitOfWork.Repository<PartyBalanceDetail>()
                .Get(request.PartyBalanceDetailDto.PartyBalanceDetailId);

            if (entity == null)
            {
                return CommandResponseFactory.Failure($"PartyBalanceDetail with ID {request.PartyBalanceDetailDto.PartyBalanceDetailId} not found.");
            }

            // ✅ Check if Balance changed → Add history
            if (entity.Balance != request.PartyBalanceDetailDto.Balance)
            {
                var history = new PartyBalanceHistory
                {
                    PartyBalanceDetailId = entity.PartyBalanceDetailId,
                    PartyBalanceId = entity.PartyBalanceId,
                    BusinessLineId = entity.BusinessLineId,
                    Balance = entity.Balance,
                    BalanceAsOfDate = entity.BalanceAsOfDate,
                    SAPBalance = entity.SAPBalance,
                    AssignedUser = entity.AssignedUser,
                    AssignedDate = entity.AssignedDate?.ToString("yyyy-MM-dd"),
                    Status = entity.Status,
                    CreatedBy = entity.LastModifiedBy,
                    DateCreated = DateTime.Now
                };

                await _unitOfWork.Repository<PartyBalanceHistory>().Add(history);
            }

            // ✅ Update entity
            _mapper.Map(request.PartyBalanceDetailDto, entity);
            await _unitOfWork.Repository<PartyBalanceDetail>().Update(entity);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("PartyBalanceDetail updated successfully.", entity.PartyBalanceDetailId);
        }
    }
}