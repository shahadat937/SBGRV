using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.TourInfo.Validators;
using SBGRV.Application.Features.TourInfos.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.TourInfos.Handlers.Commands
{
    public class CreateTourPlanCommandHandler : IRequestHandler<CreateTourPlanCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateTourPlanCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseCommandResponse> Handle(CreateTourPlanCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateTourPlanDtoValidator();
            var validationResult = await validator.ValidateAsync(request.TourPlanDto, cancellationToken);

            if (!validationResult.IsValid)
            {
                return CommandResponseFactory.Failure("Tour Plan creation failed.",
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList());
            }

            var tourPlan = _mapper.Map<TourInfo>(request.TourPlanDto);
            tourPlan = await _unitOfWork.Repository<TourInfo>().Add(tourPlan);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("Tour Plan created successfully.", tourPlan.TourId);
        }
    }
}