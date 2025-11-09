using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.CollectionOutstandingBalance;
using SBGRV.Application.DTOS.Common.Validators;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Features.CollectionOutstandingBalances.Requests.Queries;
using SBGRV.Application.Models;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.CollectionOutstandingBalances.Handlers.Queries
{
    public class GetCollectionOutstandingBalanceListRequestHandler
          : IRequestHandler<GetCollectionOutstandingBalanceListRequest, PagedResult<CollectionOutstandingBalanceDto>>
    {
        private readonly ISBGRVRepository<CollectionOutstandingBalance> _repository;
        private readonly IMapper _mapper;

        public GetCollectionOutstandingBalanceListRequestHandler(ISBGRVRepository<CollectionOutstandingBalance> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<PagedResult<CollectionOutstandingBalanceDto>> Handle(
            GetCollectionOutstandingBalanceListRequest request,
            CancellationToken cancellationToken)
        {
            // Validate query parameters
            var validator = new QueryParamsValidator();
            var validationResult = await validator.ValidateAsync(request.QueryParams);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult);

            // Filter with related Party and Executive
            var balancesQuery = _repository
                .AsQueryable()
                .Include(b => b.Party)
                    .ThenInclude(p => p.Executive)
                .Where(b => string.IsNullOrEmpty(request.QueryParams.SearchText)
                            || b.PartyId.ToString().Contains(request.QueryParams.SearchText));

            // Total count before paging
            var totalCount = await balancesQuery.CountAsync(cancellationToken);

            // Apply paging and ordering
            var balances = await balancesQuery
                .OrderByDescending(b => b.Id)
                .Skip((request.QueryParams.PageNumber - 1) * request.QueryParams.PageSize)
                .Take(request.QueryParams.PageSize)
                .ToListAsync(cancellationToken);

            // Map to DTO
            var balanceDtos = _mapper.Map<List<CollectionOutstandingBalanceDto>>(balances);

            // Return paged result
            return new PagedResult<CollectionOutstandingBalanceDto>(
                balanceDtos, totalCount, request.QueryParams.PageNumber, request.QueryParams.PageSize);
        }
    }
}
