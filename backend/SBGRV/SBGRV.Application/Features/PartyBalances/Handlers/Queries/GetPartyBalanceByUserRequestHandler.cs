using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.PartyBalance;
using SBGRV.Application.DTOS.TourInfo;
using SBGRV.Application.Features.PartyBalances.Requests.Queries;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.PartyBalances.Handlers.Queries
{
    public class GetPartyBalanceByUserRequestHandler : IRequestHandler<GetPartyBalanceByUserRequest, List<CollectionByUserDto>>
    {
        private readonly ISBGRVRepository<object> _partyBalanceRepository;
        private readonly IMapper _mapper;

        public GetPartyBalanceByUserRequestHandler(ISBGRVRepository<object> partyBalanceRepository, IMapper mapper)
        {
            _partyBalanceRepository = partyBalanceRepository;
            _mapper = mapper;
        }

        public async Task<List<CollectionByUserDto>> Handle(GetPartyBalanceByUserRequest request, CancellationToken cancellationToken)
        {
            var spQuery = $"EXEC spGetPartyBalanceByUser '{request.AssignedUser}'";
            DataTable dataTable = _partyBalanceRepository.ExecWithSqlQuery(spQuery);

            if (dataTable == null || dataTable.Rows.Count == 0)
                return new List<CollectionByUserDto>();

            // ✅ Correct way to map each DataRow → DTO
            var result = dataTable.AsEnumerable()
                .Select(row => _mapper.Map<CollectionByUserDto>(row))
                .ToList();

            return result;
        }

    }
}
