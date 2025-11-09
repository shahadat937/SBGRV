using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.PartyBalanceRecovery;
using SBGRV.Application.DTOS.RecoveryCollection;
using SBGRV.Application.Features.PartyBalanceRecoveries.Requests.Queries;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.PartyBalanceRecoveries.Handlers.Queries
{
    public class GetPartyBalanceRecoveryRequestHandler : IRequestHandler<GetPartyBalanceRecoveryByUserRequest, List<PartyBalanceRecoveryByUserDto>>
    {
        private readonly ISBGRVRepository<object> _partyBalanceRepository;
        private readonly IMapper _mapper;

        public GetPartyBalanceRecoveryRequestHandler(ISBGRVRepository<object> partyBalanceRepository, IMapper mapper)
        {
            _partyBalanceRepository = partyBalanceRepository;
            _mapper = mapper;
        }

        public async Task<List<PartyBalanceRecoveryByUserDto>> Handle(GetPartyBalanceRecoveryByUserRequest request, CancellationToken cancellationToken)
        {
            var spQuery = $"EXEC spGetPartyBalanceRecoveryByUser '{request.CreatedBy}', '{request.StartDate:yyyy-MM-dd}', '{request.EndDate:yyyy-MM-dd}'";
            DataTable dataTable = _partyBalanceRepository.ExecWithSqlQuery(spQuery);

            if (dataTable == null || dataTable.Rows.Count == 0)
                return new List<PartyBalanceRecoveryByUserDto>();

            var result = dataTable.AsEnumerable()
                .Select(row => _mapper.Map<PartyBalanceRecoveryByUserDto>(row))
                .ToList();

            return result;
        }
    }


}
