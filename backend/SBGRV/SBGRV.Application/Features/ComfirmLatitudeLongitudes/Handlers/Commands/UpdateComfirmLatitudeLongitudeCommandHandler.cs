using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.ComfirmLatitudeLongitude.Validators;
using SBGRV.Application.Features.ComfirmLatitudeLongitudes.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.ComfirmLatitudeLongitudes.Handlers.Commands
{
    public class UpdateComfirmLatitudeLongitudeCommandHandler : IRequestHandler<UpdateComfirmLatitudeLongitudeCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateComfirmLatitudeLongitudeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseCommandResponse> Handle(UpdateComfirmLatitudeLongitudeCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();
            var validator = new ComfirmLatitudeLongitudeDtoValidator();
            var validationResult = await validator.ValidateAsync(request.ComfirmLatitudeLongitudeDto, cancellationToken);

            if (!validationResult.IsValid)
            {
                response.Success = false;
                response.Message = "Update Failed";
                response.Errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return response;
            }

            var entity = await _unitOfWork.Repository<ComfirmLatitudeLongitude>().Get(request.ComfirmLatitudeLongitudeDto.Id);
            if (entity == null)
            {
                response.Success = false;
                response.Message = $"ComfirmLatitudeLongitude with ID {request.ComfirmLatitudeLongitudeDto.Id} not found";
                return response;
            }

            _mapper.Map(request.ComfirmLatitudeLongitudeDto, entity);
            await _unitOfWork.Save();

            response.Success = true;
            response.Message = "Update Successful";
            response.Id = entity.Id;

            return response;
        }
    }
}
