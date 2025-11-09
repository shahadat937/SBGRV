using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.Features.PartyBalances.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.PartyBalances.Handlers.Commands
{
    public class UpdatePartyBalanceCommandHandler : IRequestHandler<UpdatePartyBalanceCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdatePartyBalanceCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseCommandResponse> Handle(UpdatePartyBalanceCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<PartyBalance>().Get(request.PartyBalanceDto.PartyBalanceId);

            if (entity == null)
            {
                return CommandResponseFactory.Failure("PartyBalance not found.");
            }

            _mapper.Map(request.PartyBalanceDto, entity);
            await _unitOfWork.Repository<PartyBalance>().Update(entity);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("PartyBalance updated successfully", entity.PartyBalanceId);
        }
    }
}