using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.TourInfo;
using SBGRV.Application.Features.TourInfos.Requests.Queries;
using SBGRV.Application.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.TourInfos.Handlers.Queries
{
    public class GetTourInfoByUserWithPaginatorRequestHandler
        : IRequestHandler<GetTourInfoByUserWithPaginatorRequest, PagedResult<MyAssignedPartyDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetTourInfoByUserWithPaginatorRequestHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PagedResult<MyAssignedPartyDto>> Handle(GetTourInfoByUserWithPaginatorRequest request, CancellationToken cancellationToken)
        {
            // Execute stored procedure and convert result to DataTable
            var spQuery = $"EXEC [spGetTourInfoByUser] '{request.LoginUserId}'";
            var resultTable = _unitOfWork.Repository<object>().ExecWithSqlQuery(spQuery);

            if (resultTable == null || resultTable.Rows.Count == 0)
                return new PagedResult<MyAssignedPartyDto>(new List<MyAssignedPartyDto>(), 0, request.QueryParams.PageNumber, request.QueryParams.PageSize);

            // Convert DataTable → IEnumerable<DataRow> → DTOs
            var dataRows = resultTable.AsEnumerable();
            var mappedResults = _mapper.Map<List<MyAssignedPartyDto>>(dataRows);

            // Apply optional search filtering
            if (!string.IsNullOrEmpty(request.QueryParams.SearchText))
            {
                mappedResults = mappedResults
                    .Where(x => x.PartyName.Contains(request.QueryParams.SearchText, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Pagination
            var totalCount = mappedResults.Count;
            var pagedData = mappedResults
                .Skip((request.QueryParams.PageNumber - 1) * request.QueryParams.PageSize)
                .Take(request.QueryParams.PageSize)
                .ToList();

            return new PagedResult<MyAssignedPartyDto>(pagedData, totalCount, request.QueryParams.PageNumber, request.QueryParams.PageSize);
        }
    }
}
