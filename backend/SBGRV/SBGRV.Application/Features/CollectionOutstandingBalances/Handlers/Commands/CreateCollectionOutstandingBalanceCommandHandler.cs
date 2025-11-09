using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.BusinessLine.Validators;
using SBGRV.Application.DTOS.CollectionOutstandingBalance.Validators;
using SBGRV.Application.Features.CollectionOutstandingBalances.Requests.Commands;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.CollectionOutstandingBalances.Handlers.Commands
{
    public class CreateCollectionOutstandingBalanceCommandHandler : IRequestHandler<CreateCollectionOutstandingBalanceCommand, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateCollectionOutstandingBalanceCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseCommandResponse> Handle(CreateCollectionOutstandingBalanceCommand request, CancellationToken cancellationToken)
        {
            var validator = new CollectionOutstandingBalanceDtoValidator();
            var validationResult = await validator.ValidateAsync(request.CollectionOutstandingBalanceDto);
            if (!validationResult.IsValid)
            {
                return CommandResponseFactory.Failure("Collection Outstanding Balance Creation faild.", validationResult.Errors.Select(e => e.ErrorMessage).ToList());
            }
            var entity = _mapper.Map<CollectionOutstandingBalance>(request.CollectionOutstandingBalanceDto);
            entity = await _unitOfWork.Repository<CollectionOutstandingBalance>().Add(entity);
            await _unitOfWork.Save();

            return CommandResponseFactory.Success("Collection Outstanding Balance created successfully.", entity.Id);
        }
    }
}