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
    public class CreateComfirmLatitudeLongitudeCommandHandler : IRequestHandler<CreateComfirmLatitudeLongitudeCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateComfirmLatitudeLongitudeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseCommandResponse> Handle(CreateComfirmLatitudeLongitudeCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();
            var validator = new ComfirmLatitudeLongitudeDtoValidator();
            var validationResult = await validator.ValidateAsync(request.CreateComfirmLatitudeLongitudeDto, cancellationToken);

            if (!validationResult.IsValid)
            {
                response.Success = false;
                response.Message = "Creation Failed";
                response.Errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            }
            else
            {
                var entity = _mapper.Map<ComfirmLatitudeLongitude>(request.CreateComfirmLatitudeLongitudeDto);

                entity = await _unitOfWork.Repository<ComfirmLatitudeLongitude>().Add(entity);
                await _unitOfWork.Save();

                response.Success = true;
                response.Message = "Creation Successful";
                response.Id = entity.Id;
            }

            return response;
        }
    }
}
