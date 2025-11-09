using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.PartyBalanceDetails;
using SBGRV.Application.Features.PartyBalanceDetails.Requests.Commands;
using SBGRV.Application.Models;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Threading;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SBGRV.Application.Features.PartyBalances.Requests.Commands
{
    public class CreatePartyBalanceWithDetailsRequestHandler : IRequestHandler<CreatePartyBalanceWithDetailsRequest, BaseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreatePartyBalanceWithDetailsRequestHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseCommandResponse> Handle(CreatePartyBalanceWithDetailsRequest request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();

            try
            {
                // Begin transaction
                await _unitOfWork.BeginTransactionAsync();

                // Map DTO to domain
                var partyBalance = _mapper.Map<PartyBalance>(request.PartyBalance);

                // Save PartyBalance
                var savedPartyBalance = await _unitOfWork.Repository<PartyBalance>().Add(partyBalance);
                await _unitOfWork.Save();

                // Save each PartyBalanceDetail and assign PartyBalanceId
                foreach (var detailDto in request.PartyBalanceDetails)
                {
                    var detail = _mapper.Map<PartyBalanceDetail>(detailDto);
                    detail.PartyBalanceId = savedPartyBalance.PartyBalanceId;
                    await _unitOfWork.Repository<PartyBalanceDetail>().Add(detail);
                }

                // Commit all changes
                await _unitOfWork.Save();
                await _unitOfWork.CommitTransactionAsync();

                response.Success = true;
                response.Message = "PartyBalance with details saved successfully.";
                response.Id = savedPartyBalance.PartyBalanceId;
            }
            catch (Exception ex)
            {
                // Rollback in case of error
                await _unitOfWork.RollbackTransactionAsync();
                response.Success = false;
                response.Message = $"Error saving PartyBalance with details: {ex.Message}";
                response.Errors = new List<string> { ex.InnerException?.Message ?? ex.Message };
            }

            return response;
        }
    }
}