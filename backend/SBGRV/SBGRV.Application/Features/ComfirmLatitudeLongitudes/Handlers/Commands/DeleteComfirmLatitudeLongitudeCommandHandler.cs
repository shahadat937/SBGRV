using MediatR;
using SBGRV.Application.Contracts.Persistence;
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
    public class DeleteComfirmLatitudeLongitudeCommandHandler : IRequestHandler<DeleteComfirmLatitudeLongitudeCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteComfirmLatitudeLongitudeCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseCommandResponse> Handle(DeleteComfirmLatitudeLongitudeCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();
            var entity = await _unitOfWork.Repository<ComfirmLatitudeLongitude>().Get(request.Id);

            if (entity == null)
            {
                response.Success = false;
                response.Message = $"ComfirmLatitudeLongitude with ID {request.Id} not found";
                return response;
            }

            await _unitOfWork.Repository<ComfirmLatitudeLongitude>().Delete(entity);
            await _unitOfWork.Save();

            response.Success = true;
            response.Message = "Deletion Successful";
            response.Id = request.Id;

            return response;
        }
    }
}
