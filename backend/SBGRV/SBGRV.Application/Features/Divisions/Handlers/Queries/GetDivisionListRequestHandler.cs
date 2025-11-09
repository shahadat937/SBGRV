using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.Common.Validators;
using SBGRV.Application.DTOS.Division;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Features.Divisions.Requests.Queries;
using SBGRV.Application.Models;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Divisions.Handlers.Queries
{
    public class GetDivisionListRequestHandler : IRequestHandler<GetDivisionListRequest, PagedResult<DivisionDto>>
    {
        private readonly ISBGRVRepository<Division> _repository;
        private readonly IMapper _mapper;

        public GetDivisionListRequestHandler(ISBGRVRepository<Division> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<PagedResult<DivisionDto>> Handle(GetDivisionListRequest request, CancellationToken cancellationToken)
        {
            // ✅ Validate query params
            var validator = new QueryParamsValidator();
            var validationResult = await validator.ValidateAsync(request.QueryParams, cancellationToken);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult);

            // ✅ Filter query
            IQueryable<Division> query = _repository.FilterWithInclude(
                x => (x.Name.Contains(request.QueryParams.SearchText) || string.IsNullOrEmpty(request.QueryParams.SearchText))
            );

            // ✅ Total count before pagination
            var totalCount = query.Count();

            // ✅ Apply ordering and pagination
            var pagedData = query
                .OrderByDescending(x => x.Id)
                .Skip((request.QueryParams.PageNumber - 1) * request.QueryParams.PageSize)
                .Take(request.QueryParams.PageSize)
                .ToList(); // ✅ Materialize query here!

            // ✅ Map to DTO
            var dtoList = _mapper.Map<List<DivisionDto>>(pagedData);

            // ✅ Return paged result
            return new PagedResult<DivisionDto>(dtoList, totalCount, request.QueryParams.PageNumber, request.QueryParams.PageSize);
        }
    }
}
