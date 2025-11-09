using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.Common.Validators;
using SBGRV.Application.DTOS.Party;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Features.Parties.Requests.Queries;
using SBGRV.Application.Models;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Parties.Handlers.Queries
{
    public class GetPartyListRequestHandler : IRequestHandler<GetPartyListRequest, PagedResult<PartyDto>>
    {
        private readonly ISBGRVRepository<Party> _partyRepository;
        private readonly IMapper _mapper;

        public GetPartyListRequestHandler(ISBGRVRepository<Party> partyRepository, IMapper mapper)
        {
            _partyRepository = partyRepository;
            _mapper = mapper;
        }

        public async Task<PagedResult<PartyDto>> Handle(GetPartyListRequest request, CancellationToken cancellationToken)
        {
            // Validate QueryParams
            var validator = new QueryParamsValidator();
            var validationResult = await validator.ValidateAsync(request.QueryParams);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult);


            // ✅ Filter + Include Executive data
            var parties = _partyRepository.AsQueryable()
                .Include(p => p.Executive)
                .Where(x => x.PartyName!.Contains(request.QueryParams.SearchText)
                            || string.IsNullOrEmpty(request.QueryParams.SearchText));

            // Total count
            var totalCount = parties.Count();

            // Order, Skip, Take
            parties = parties
                .OrderByDescending(x => x.PartyId)
                .Skip((request.QueryParams.PageNumber - 1) * request.QueryParams.PageSize)
                .Take(request.QueryParams.PageSize);

            // Map to DTO
            var partyDtos = _mapper.Map<List<PartyDto>>(parties);

            // Build paged result
            var result = new PagedResult<PartyDto>(partyDtos, totalCount, request.QueryParams.PageNumber, request.QueryParams.PageSize);

            return result;
        }
    }
}
