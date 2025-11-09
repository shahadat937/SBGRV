using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.TourInfo;
using SBGRV.Application.Features.TourInfos.Requests.Queries;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.TourInfos.Handlers.Queries
{

    public class GetLatestPendingTourDateHandler : IRequestHandler<GetPendingTourDatesRequest, PendingTourDateDto>
    {
        private readonly ISBGRVRepository<object> _repository;
        private readonly IMapper _mapper;

        public GetLatestPendingTourDateHandler(ISBGRVRepository<object> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<PendingTourDateDto> Handle(GetPendingTourDatesRequest request, CancellationToken cancellationToken)
        {
            var spQuery = $"EXEC GetLatestPendingTourDateByUserAndBalanceId '{request.AssignedUser}', {request.PartyBalanceDetailId}";
            DataTable dataTable = _repository.ExecWithSqlQuery(spQuery);

            if (dataTable == null || dataTable.Rows.Count == 0)
                return null;

            var result = _mapper.Map<PendingTourDateDto>(dataTable.Rows[0]);
            return result;
        }
    }


}
