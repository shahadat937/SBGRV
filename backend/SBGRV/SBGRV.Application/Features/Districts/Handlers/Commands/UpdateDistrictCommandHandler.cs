using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.District.Validators;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Features.Districts.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Districts.Handlers.Commands
{
    public class UpdateDistrictCommandHandler : IRequestHandler<UpdateDistrictCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ISBGRVRepository<District> _districtRepository;

        public UpdateDistrictCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ISBGRVRepository<District> districtRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _districtRepository = districtRepository;
        }

        public async Task<BaseCommandResponse> Handle(UpdateDistrictCommand request, CancellationToken cancellationToken)
        {
            var validator = new UpdateDistrictDtoValidator();
            var validationResult = await validator.ValidateAsync(request.DistrictDto);

            if (!validationResult.IsValid)
            {
                return CommandResponseFactory.Failure(
                    "Update failed due to validation errors.",
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()
                );
            }

            var district = await _unitOfWork.Repository<District>().Get(request.DistrictDto.Id);
            if (district == null)
                throw new NotFoundException(nameof(District), request.DistrictDto.Id);

            var districtNameNormalized = request.DistrictDto.Name.Trim().ToLower().Replace(" ", string.Empty);
            var existingDistrict = _districtRepository.Where(x =>
                x.Name.ToLower().Replace(" ", string.Empty) == districtNameNormalized &&
                x.Id != request.DistrictDto.Id);

            if (existingDistrict.Any())
            {
                return CommandResponseFactory.Failure(
                    $"Update failed. District '{request.DistrictDto.Name}' already exists.",
                    new List<string> { $"Duplicate name: {request.DistrictDto.Name}" }
                );
            }

            _mapper.Map(request.DistrictDto, district);

            await _unitOfWork.Repository<District>().Update(district);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("District updated successfully.", district.Id);
        }
    }
}