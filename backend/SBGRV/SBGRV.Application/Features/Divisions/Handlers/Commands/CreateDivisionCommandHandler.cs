using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.Division.Validators;
using SBGRV.Application.Features.Divisions.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Divisions.Handlers.Commands
{
    public class CreateDivisionCommandHandler : IRequestHandler<CreateDivisionCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ISBGRVRepository<Division> _divisionRepository;

        public CreateDivisionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ISBGRVRepository<Division> divisionRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _divisionRepository = divisionRepository;
        }

        public async Task<BaseCommandResponse> Handle(CreateDivisionCommand request, CancellationToken cancellationToken)
        {
            // ✅ Validate DTO
            var validator = new CreateDivisionDtoValidator();
            var validationResult = await validator.ValidateAsync(request.DivisionDto, cancellationToken);

            if (!validationResult.IsValid)
            {
                return CommandResponseFactory.Failure(
                    "Division creation failed.",
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()
                );
            }

            // ✅ Check for duplicate division name
            var divisionName = request.DivisionDto.Name.Trim().ToLower().Replace(" ", string.Empty);
            if (_divisionRepository.Where(d => d.Name.ToLower().Replace(" ", "") == divisionName).Any())
            {
                return CommandResponseFactory.Failure($"Creation failed: '{request.DivisionDto.Name}' already exists.");
            }

            // ✅ Map and Save
            var division = _mapper.Map<Division>(request.DivisionDto);
            division = await _unitOfWork.Repository<Division>().Add(division);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("Division created successfully.", division.Id);
        }
    }
}