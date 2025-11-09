using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.CollectionOutstandingBalance;
using SBGRV.Application.DTOS.Common.Validators;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Features.CollectionOutstandingBalances.Requests.Queries;
using SBGRV.Application.Models;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.CollectionOutstandingBalances.Handlers.Queries
{
    public class GetCollectionOutstandingBalanceListV2RequestHandler
        : IRequestHandler<GetCollectionOutstandingBalanceListV2Request, QueryResponse<PagedResult<CollectionOutstandingBalanceDto>>>
    {
        private readonly ISBGRVRepository<CollectionOutstandingBalance> _repository;
        private readonly IMapper _mapper;

        public GetCollectionOutstandingBalanceListV2RequestHandler(
            ISBGRVRepository<CollectionOutstandingBalance> repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<QueryResponse<PagedResult<CollectionOutstandingBalanceDto>>> Handle(
            GetCollectionOutstandingBalanceListV2Request request,
            CancellationToken cancellationToken)
        {
            if (request.queryParams == null)
            {
                return new QueryResponse<PagedResult<CollectionOutstandingBalanceDto>>
                {
                    Success = false,
                    Message = "Query parameters are required."
                };
            }

            // Validate query parameters
            var validator = new QueryParamsValidator();
            var validationResult = await validator.ValidateAsync(request.queryParams);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}").ToList();
                return new QueryResponse<PagedResult<CollectionOutstandingBalanceDto>>
                {
                    Success = false,
                    Message = "Validation failed",
                    Errors = errors
                };
            }

            // Filter with related Party and Executive
            var balancesQuery = _repository
                .AsQueryable()
                .Include(b => b.Party)
                    .ThenInclude(p => p.Executive)
                .Where(b => string.IsNullOrEmpty(request.queryParams.SearchText)
                            || b.PartyId.ToString().Contains(request.queryParams.SearchText));

            // Total count before paging
            var totalCount = await balancesQuery.CountAsync(cancellationToken);

            // Apply paging and ordering
            var balances = await balancesQuery
                .OrderByDescending(b => b.Id)
                .Skip((request.queryParams.PageNumber - 1) * request.queryParams.PageSize)
                .Take(request.queryParams.PageSize)
                .ToListAsync(cancellationToken);

            // Map to DTO
            var balanceDtos = _mapper.Map<List<CollectionOutstandingBalanceDto>>(balances);

            // Wrap in paged result
            var pagedResult = new PagedResult<CollectionOutstandingBalanceDto>(
                balanceDtos, totalCount, request.queryParams.PageNumber, request.queryParams.PageSize);

            return new QueryResponse<PagedResult<CollectionOutstandingBalanceDto>>
            {
                Success = true,
                Data = pagedResult
            };
        }
    }
}
