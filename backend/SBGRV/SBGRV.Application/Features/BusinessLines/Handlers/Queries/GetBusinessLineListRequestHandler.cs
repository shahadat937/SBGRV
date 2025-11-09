using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.BusinessLine;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.DTOS.Common.Validators;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Features.BusinessLines.Requests.Queries;
using SBGRV.Application.Models;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.BusinessLines.Handlers.Queries
{
    public class GetBusinessLineListRequestHandler : IRequestHandler<GetBusinessLineListRequest, PagedResult<BusinessLineDto>>
    {
        private readonly ISBGRVRepository<BusinessLine> _BusinessLineRepository;
        private readonly IMapper _mapper;
        public GetBusinessLineListRequestHandler(ISBGRVRepository<BusinessLine> BusinessLineRepository, IMapper mapper)
        {
            _BusinessLineRepository = BusinessLineRepository;
            _mapper = mapper;
        }
        public async Task<PagedResult<BusinessLineDto>> Handle(GetBusinessLineListRequest request, CancellationToken cancellationToken)
        {
            if (request.QueryParams == null)
                request.QueryParams = new QueryParams(); // ensure not null
            var validator = new QueryParamsValidator();
            var validationResult = await validator.ValidateAsync(request.QueryParams);

            if (validationResult.IsValid == false)
                throw new ValidationException(validationResult);

            IQueryable<BusinessLine> BusinessLines = _BusinessLineRepository.FilterWithInclude(x => (x.BusinesslineName.Contains(request.QueryParams.SearchText) || String.IsNullOrEmpty(request.QueryParams.SearchText)));
            var totalCount = BusinessLines.Count();
            BusinessLines = BusinessLines.OrderByDescending(x => x.BusinesslineId).Skip((request.QueryParams.PageNumber - 1) * request.QueryParams.PageSize).Take(request.QueryParams.PageSize);

            var BusinessLineDtos = _mapper.Map<List<BusinessLineDto>>(BusinessLines);
            var result = new PagedResult<BusinessLineDto>(BusinessLineDtos, totalCount, request.QueryParams.PageNumber, request.QueryParams.PageSize);

            return result;


        }
    }

}
