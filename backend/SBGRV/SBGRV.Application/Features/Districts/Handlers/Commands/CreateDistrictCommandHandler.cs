using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.District.Validators;
using SBGRV.Application.Features.Districts.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Districts.Handlers.Commands
{
    public class CreateDistrictCommandHandler : IRequestHandler<CreateDistrictCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateDistrictCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseCommandResponse> Handle(CreateDistrictCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateDistrictDtoValidator();
            var validationResult = await validator.ValidateAsync(request.DistrictDto);

            if (!validationResult.IsValid)
            {
                return CommandResponseFactory.Failure(
                    "District creation failed.",
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()
                );
            }

            var district = _mapper.Map<District>(request.DistrictDto);

            district = await _unitOfWork.Repository<District>().Add(district);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("District created successfully.", district.Id);
        }
    }
}