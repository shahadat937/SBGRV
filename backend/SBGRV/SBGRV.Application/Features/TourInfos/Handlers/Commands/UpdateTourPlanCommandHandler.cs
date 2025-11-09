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
    public class UpdateTourPlanCommandHandler : IRequestHandler<UpdateTourPlanCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateTourPlanCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseCommandResponse> Handle(UpdateTourPlanCommand request, CancellationToken cancellationToken)
        {
            var validator = new UpdateTourPlanDtoValidator();
            var validationResult = await validator.ValidateAsync(request.TourPlanDto, cancellationToken);

            if (!validationResult.IsValid)
            {
                return CommandResponseFactory.Failure("Tour Plan update failed.",
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList());
            }

            var tourPlan = await _unitOfWork.Repository<TourInfo>().Get(request.TourPlanDto.TourId);
            if (tourPlan == null)
            {
                return CommandResponseFactory.Failure("Tour Plan not found.");
            }

            _mapper.Map(request.TourPlanDto, tourPlan);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("Tour Plan updated successfully.", tourPlan.TourId);
        }
    }
}