using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.Common.Validators;
using SBGRV.Application.DTOS.District;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Features.Districts.Requests.Queries;
using SBGRV.Application.Models;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Districts.Handlers.Queries
{
    public class GetDistrictListRequestHandler : IRequestHandler<GetDistrictListRequest, PagedResult<DistrictDto>>
    {
        private readonly ISBGRVRepository<District> _repository;
        private readonly IMapper _mapper;

        public GetDistrictListRequestHandler(ISBGRVRepository<District> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<PagedResult<DistrictDto>> Handle(GetDistrictListRequest request, CancellationToken cancellationToken)
        {
            // Validate query parameters
            var validator = new QueryParamsValidator();
            var validationResult = await validator.ValidateAsync(request.QueryParams, cancellationToken);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult);

            // Filtering
            IQueryable<District> query = _repository.FilterWithInclude(
                x => (x.Name.Contains(request.QueryParams.SearchText) || string.IsNullOrEmpty(request.QueryParams.SearchText)),
                "Division"
            );

        

            // Count total
            var totalCount = query.Count();

            // Apply paging
            query = query
                .OrderByDescending(x => x.Id)
                .Skip((request.QueryParams.PageNumber - 1) * request.QueryParams.PageSize)
                .Take(request.QueryParams.PageSize);

            // MATERIALIZE the query before mapping
            var districtList = query.ToList();

            // Map to DTO
            var dtoList = _mapper.Map<List<DistrictDto>>(districtList);

            return new PagedResult<DistrictDto>(dtoList, totalCount, request.QueryParams.PageNumber, request.QueryParams.PageSize);
        }
    }
}
