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



    public class GetTourInfoByUserRequestHandler : IRequestHandler<GetTourInfoByUserRequest, List<MyAssignedPartyDto>>
    {
        private readonly ISBGRVRepository<object> _tourInfoRepository;
        private readonly IMapper _mapper;

        public GetTourInfoByUserRequestHandler(ISBGRVRepository<object> tourInfoRepository, IMapper mapper)
        {
            _tourInfoRepository = tourInfoRepository;
            _mapper = mapper;
        }

        public async Task<List<MyAssignedPartyDto>> Handle(GetTourInfoByUserRequest request, CancellationToken cancellationToken)
        {
            var spQuery = $"EXEC [spGetTourInfoByUser] '{request.AssignedUserId}'";

            DataTable dataTable = _tourInfoRepository.ExecWithSqlQuery(spQuery);

            if (dataTable == null || dataTable.Rows.Count == 0)
                return new List<MyAssignedPartyDto>();

            // ✅ Convert DataTable → IEnumerable<DataRow> → AutoMapper
            var dataRows = dataTable.AsEnumerable();

            var result = _mapper.Map<List<MyAssignedPartyDto>>(dataRows);

            return result;
        }

    }


}
