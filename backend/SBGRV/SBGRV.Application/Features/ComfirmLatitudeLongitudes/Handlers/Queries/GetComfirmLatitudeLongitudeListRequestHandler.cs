using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.ComfirmLatitudeLongitude;
using SBGRV.Application.DTOS.Common.Validators;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Features.ComfirmLatitudeLongitudes.Requests.Queries;
using SBGRV.Application.Models;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.ComfirmLatitudeLongitudes.Handlers.Queries
{
    public class GetComfirmLatitudeLongitudeListRequestHandler : IRequestHandler<GetComfirmLatitudeLongitudeListRequest, PagedResult<ComfirmLatitudeLongitudeDto>>
    {
        private readonly ISBGRVRepository<ComfirmLatitudeLongitude> _repository;
        private readonly IMapper _mapper;

        public GetComfirmLatitudeLongitudeListRequestHandler(ISBGRVRepository<ComfirmLatitudeLongitude> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<PagedResult<ComfirmLatitudeLongitudeDto>> Handle(GetComfirmLatitudeLongitudeListRequest request, CancellationToken cancellationToken)
        {
            var validator = new QueryParamsValidator();
            var validationResult = await validator.ValidateAsync(request.QueryParams, cancellationToken);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult);

            IQueryable<ComfirmLatitudeLongitude> query = _repository.FilterWithInclude(
                x => string.IsNullOrEmpty(request.QueryParams.SearchText) ||
                     (x.Latitude.ToString().Contains(request.QueryParams.SearchText) ||
                      x.Longitude.ToString().Contains(request.QueryParams.SearchText))
            );

            var totalCount = query.Count();

            var pagedList = await query
                .OrderByDescending(x => x.Id)
                .Skip((request.QueryParams.PageNumber - 1) * request.QueryParams.PageSize)
                .Take(request.QueryParams.PageSize)
                .ToListAsync(cancellationToken);

            var dtoList = _mapper.Map<List<ComfirmLatitudeLongitudeDto>>(pagedList);

            return new PagedResult<ComfirmLatitudeLongitudeDto>(dtoList, totalCount, request.QueryParams.PageNumber, request.QueryParams.PageSize);
        }
    }
}
