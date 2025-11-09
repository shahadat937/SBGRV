using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Identity;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.RecoveryCollection.Validators;
using SBGRV.Application.Features.RecoveryCollections.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.RecoveryCollections.Handlers.Commands
{
    public class CreatePartyBalanceRecoveryCommandHandler
      : IRequestHandler<CreatePartyBalanceRecoveryCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAuditService _auditService;

        public CreatePartyBalanceRecoveryCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, IAuditService auditService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _auditService = auditService;
        }

        //public async Task<BaseCommandResponse> Handle(CreatePartyBalanceRecoveryCommand request, CancellationToken cancellationToken)
        //{
        //    // ✅ Validate DTO
        //    var validator = new CreatePartyBalanceRecoveryDtoValidator();
        //    var validationResult = await validator.ValidateAsync(request.RecoveryCollectionDto, cancellationToken);

        //    if (!validationResult.IsValid)
        //    {
        //        return CommandResponseFactory.Failure(
        //            "Validation failed",
        //            validationResult.Errors.Select(e => e.ErrorMessage).ToList()
        //        );
        //    }

        //    // ✅ Map DTO → Entity
        //    var recoveryCollection = _mapper.Map<PartyBalanceRecovery>(request.RecoveryCollectionDto);

        //    try
        //    {
        //        // ✅ Begin transaction
        //        await _unitOfWork.BeginTransactionAsync();

        //        // ✅ Insert Recovery Collection
        //        recoveryCollection = await _unitOfWork.Repository<PartyBalanceRecovery>().Add(recoveryCollection);
        //        await _unitOfWork.Save();

        //        // ✅ Commit transaction
        //        await _unitOfWork.CommitTransactionAsync();

        //        // ✅ Return success response
        //        return CommandResponseFactory.Success("Recovery collection created successfully", recoveryCollection.CollectionId);
        //    }
        //    catch (Exception ex)
        //    {
        //        {
        //            await _unitOfWork.RollbackTransactionAsync();
        //            return CommandResponseFactory.Failure("Error creating recovery collection");
        //        }
        //    }
        //}
        public async Task<BaseCommandResponse> Handle(CreatePartyBalanceRecoveryCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreatePartyBalanceRecoveryDtoValidator();
            var validationResult = await validator.ValidateAsync(request.RecoveryCollectionDto, cancellationToken);

            if (!validationResult.IsValid)
            {
                return CommandResponseFactory.Failure(
                    "Validation failed",
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()
                );
            }

            var recoveryCollection = _mapper.Map<PartyBalanceRecovery>(request.RecoveryCollectionDto);

            recoveryCollection = await _unitOfWork.Repository<PartyBalanceRecovery>().Add(recoveryCollection);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("Recovery collection created successfully", recoveryCollection.CollectionId);
        }

    }
}