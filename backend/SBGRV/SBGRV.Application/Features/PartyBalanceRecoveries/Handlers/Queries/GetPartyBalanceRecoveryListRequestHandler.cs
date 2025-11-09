using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.Common.Validators;
using SBGRV.Application.DTOS.RecoveryCollection;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Features.RecoveryCollections.Requests.Queries;
using SBGRV.Application.Models;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.RecoveryCollections.Handlers.Queries
{
    public class GetPartyBalanceRecoveryListRequestHandler : IRequestHandler<GetPartyBalanceRecoveryListRequest, PagedResult<PartyBalanceRecoveryDto>>
    {
        private readonly ISBGRVRepository<PartyBalanceRecovery> _repository;
        private readonly IMapper _mapper;

        public GetPartyBalanceRecoveryListRequestHandler(ISBGRVRepository<PartyBalanceRecovery> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<PagedResult<PartyBalanceRecoveryDto>> Handle(GetPartyBalanceRecoveryListRequest request, CancellationToken cancellationToken)
        {
            // Validate query parameters
            var validator = new QueryParamsValidator();
            var validationResult = await validator.ValidateAsync(request.QueryParams);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult);

            // Filter
            IQueryable<PartyBalanceRecovery> collections = _repository.FilterWithInclude(
                x => string.IsNullOrEmpty(request.QueryParams.SearchText) ||
                     (x.Remarks != null && x.Remarks.Contains(request.QueryParams.SearchText))
            );

            var totalCount = await collections.CountAsync();

            // Pagination
            collections = collections
                .OrderByDescending(x => x.CollectionId)
                .Skip((request.QueryParams.PageNumber - 1) * request.QueryParams.PageSize)
                .Take(request.QueryParams.PageSize);

            var collectionDtos = _mapper.Map<List<PartyBalanceRecoveryDto>>(collections);

            return new PagedResult<PartyBalanceRecoveryDto>(collectionDtos, totalCount, request.QueryParams.PageNumber, request.QueryParams.PageSize);
        }
    }
}
