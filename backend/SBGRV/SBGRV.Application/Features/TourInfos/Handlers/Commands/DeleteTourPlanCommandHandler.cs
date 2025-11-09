using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.Features.TourInfos.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.TourInfos.Handlers.Commands
{
    public class DeleteTourPlanCommandHandler : IRequestHandler<DeleteTourPlanCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteTourPlanCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseCommandResponse> Handle(DeleteTourPlanCommand request, CancellationToken cancellationToken)
        {
            var tourPlan = await _unitOfWork.Repository<TourInfo>().Get(request.TourPlanDto.TourId);

            if (tourPlan == null)
            {
                return CommandResponseFactory.Failure("Tour Plan not found.");
            }

            await _unitOfWork.Repository<TourInfo>().Delete(tourPlan);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("Tour Plan deleted successfully.", tourPlan.TourId);
        }
    }
}