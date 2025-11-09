using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.PartyBalanceDetails;
using SBGRV.Application.DTOS.TourInfo;
using SBGRV.Application.Features.PartyBalanceDetails.Requests.Queries;
using SBGRV.Application.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.PartyBalanceDetails.Handlers.Queries
{
    public class GetPartyBalanceDetailsByUserWithPaginatorRequestHandler
        : IRequestHandler<GetPartyBalanceDetailsByUserWithPaginatorRequest, PagedResult<PartyBalanceDetailsByUserDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetPartyBalanceDetailsByUserWithPaginatorRequestHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PagedResult<PartyBalanceDetailsByUserDto>> Handle(GetPartyBalanceDetailsByUserWithPaginatorRequest request, CancellationToken cancellationToken)
        {
            // Build stored procedure query
            var spQuery = $"EXEC [spGetPartyBalanceByUser] '{request.CreatedBy}'";

            // Execute stored procedure and get DataTable
            var resultTable = _unitOfWork.Repository<object>().ExecWithSqlQuery(spQuery);

            if (resultTable == null || resultTable.Rows.Count == 0)
                return new PagedResult<PartyBalanceDetailsByUserDto>(new List<PartyBalanceDetailsByUserDto>(), 0, request.QueryParams.PageNumber, request.QueryParams.PageSize);

            // Convert DataTable to IEnumerable<DataRow> and map each row individually
            var dataRows = resultTable.AsEnumerable();
            var mappedResults = dataRows
                .Select(row => _mapper.Map<PartyBalanceDetailsByUserDto>(row))
                .ToList();

            // Optional search filtering
            if (!string.IsNullOrEmpty(request.QueryParams.SearchText))
            {
                mappedResults = mappedResults
                    .Where(x => x.PartyName != null && x.PartyName.Contains(request.QueryParams.SearchText, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Pagination
            var totalCount = mappedResults.Count;
            var pagedData = mappedResults
                .Skip((request.QueryParams.PageNumber - 1) * request.QueryParams.PageSize)
                .Take(request.QueryParams.PageSize)
                .ToList();

            return new PagedResult<PartyBalanceDetailsByUserDto>(pagedData, totalCount, request.QueryParams.PageNumber, request.QueryParams.PageSize);



            
        }
    }
}