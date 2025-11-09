using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.Division.Validators;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Features.Divisions.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Divisions.Handlers.Commands
{
    public class UpdateDivisionCommandHandler : IRequestHandler<UpdateDivisionCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ISBGRVRepository<Division> _divisionRepository;

        public UpdateDivisionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ISBGRVRepository<Division> divisionRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _divisionRepository = divisionRepository;
        }

        public async Task<BaseCommandResponse> Handle(UpdateDivisionCommand request, CancellationToken cancellationToken)
        {
            // ✅ Validate DTO
            var validator = new UpdateDivisionDtoValidator();
            var validationResult = await validator.ValidateAsync(request.DivisionDto, cancellationToken);

            if (!validationResult.IsValid)
            {
                return CommandResponseFactory.Failure(
                    "Division update failed.",
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()
                );
            }

            // ✅ Check if Division exists
            var division = await _unitOfWork.Repository<Division>().Get(request.DivisionDto.Id);
            if (division == null)
            {
                return CommandResponseFactory.Failure($"Division with ID {request.DivisionDto.Id} not found.");
            }

            // ✅ Check for duplicate name
            var divisionName = request.DivisionDto.Name.Trim().ToLower().Replace(" ", string.Empty);
            var existingDivision = _divisionRepository
                .Where(d => d.Name.ToLower().Replace(" ", "") == divisionName && d.Id != request.DivisionDto.Id);

            if (existingDivision.Any())
            {
                return CommandResponseFactory.Failure($"Update Failed: '{request.DivisionDto.Name}' already exists.");
            }

            // ✅ Map and Update
            _mapper.Map(request.DivisionDto, division);
            await _unitOfWork.Repository<Division>().Update(division);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("Division updated successfully.", division.Id);
        }
    }
}