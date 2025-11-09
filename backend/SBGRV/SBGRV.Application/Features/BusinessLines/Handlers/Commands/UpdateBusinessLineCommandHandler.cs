using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.BusinessLine.Validators;
using SBGRV.Application.DTOS.District.Validators;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Features.BusinessLines.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using SendGrid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.BusinessLines.Handlers.Commands
{
    public class UpdateBusinessLineCommandHandler : IRequestHandler<UpdateBusinessLineCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ISBGRVRepository<BusinessLine> _businessLineRepository;

        public UpdateBusinessLineCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ISBGRVRepository<BusinessLine> businessLineRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _businessLineRepository = businessLineRepository;
        }

        public async Task<BaseCommandResponse> Handle(UpdateBusinessLineCommand request, CancellationToken cancellationToken)
        {
            var validator = new UpdateBusinessLineDtoValidator();
            var validationResult = await validator.ValidateAsync(request.BusinessLineDto);

            if (!validationResult.IsValid)
            {
                return CommandResponseFactory.Failure(
                    "Update failed due to validation errors.",
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()
                );
            }

            var existingEntity = await _unitOfWork.Repository<BusinessLine>().Get(request.BusinessLineDto.BusinesslineId);

            if (existingEntity == null)
            {
                throw new NotFoundException(nameof(BusinessLine), request.BusinessLineDto.BusinesslineId);
            }

            // Map updated values to existing entity
            _mapper.Map(request.BusinessLineDto, existingEntity);

            await _unitOfWork.Repository<BusinessLine>().Update(existingEntity);
            await _unitOfWork.Save();

            // Use CommandResponseFactory for consistency
            return CommandResponseFactory.Success("Business Line updated successfully.",existingEntity.BusinesslineId);
        }
    }


}

