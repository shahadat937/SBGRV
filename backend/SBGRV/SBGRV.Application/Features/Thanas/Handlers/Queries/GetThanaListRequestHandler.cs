using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.Common.Validators;
using SBGRV.Application.DTOS.Thana;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Features.Thanas.Requests.Queries;
using SBGRV.Application.Models;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Thanas.Handlers.Queries
{
    public class GetThanaListRequestHandler : IRequestHandler<GetThanaListRequest, PagedResult<ThanaDto>>
    {
        private readonly ISBGRVRepository<Thana> _repository;
        private readonly IMapper _mapper;

        public GetThanaListRequestHandler(ISBGRVRepository<Thana> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<PagedResult<ThanaDto>> Handle(GetThanaListRequest request, CancellationToken cancellationToken)
        {
            var validator = new QueryParamsValidator();
            var validationResult = await validator.ValidateAsync(request.QueryParams, cancellationToken);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult);

            // Include District navigation property
            IQueryable<Thana> query = _repository.FilterWithInclude(
                x => string.IsNullOrEmpty(request.QueryParams.SearchText) || x.Name.Contains(request.QueryParams.SearchText),
                "District"
            );

            var totalCount = query.Count();

            var pagedList = await query
                .OrderByDescending(x => x.Id)
                .Skip((request.QueryParams.PageNumber - 1) * request.QueryParams.PageSize)
                .Take(request.QueryParams.PageSize)
                .ToListAsync(cancellationToken);

            var dtoList = _mapper.Map<List<ThanaDto>>(pagedList);

            return new PagedResult<ThanaDto>(dtoList, totalCount, request.QueryParams.PageNumber, request.QueryParams.PageSize);
        }
    }
    }
