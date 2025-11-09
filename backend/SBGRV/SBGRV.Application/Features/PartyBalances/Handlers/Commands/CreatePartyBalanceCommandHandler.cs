using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.Features.PartyBalances.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.PartyBalances.Handlers.Commands
{
    public class CreatePartyBalanceCommandHandler : IRequestHandler<CreatePartyBalanceCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreatePartyBalanceCommandHandler> _logger;

        public CreatePartyBalanceCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CreatePartyBalanceCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<BaseCommandResponse> Handle(CreatePartyBalanceCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<PartyBalance>(request.PartyBalanceDto);
            await _unitOfWork.Repository<PartyBalance>().Add(entity);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("PartyBalance created successfully", entity.PartyBalanceId);
        }
    }
}