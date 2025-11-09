using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.BusinessLine;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.DTOS.Common.Validators;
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
   
    public class GetBusinessLineListV2RequestHandler : IRequestHandler<GetBusinessLineListV2Request, QueryResponse<PagedResult<BusinessLineDto>>>
    {
        private readonly ISBGRVRepository<BusinessLine> _businessLineRepository;
        private readonly IMapper _mapper;

        public GetBusinessLineListV2RequestHandler(ISBGRVRepository<BusinessLine> businessLineRepository, IMapper mapper)
        {
            _businessLineRepository = businessLineRepository;
            _mapper = mapper;
        }

        public async Task<QueryResponse<PagedResult<BusinessLineDto>>> Handle(GetBusinessLineListV2Request request, CancellationToken cancellationToken)
        {
            if (request.queryParams == null)
                request.queryParams = new QueryParams(); // ensure not null
            // Validation
            var validator = new QueryParamsValidator();
            var validationResult = await validator.ValidateAsync(request.queryParams);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}").ToList();
                return new QueryResponse<PagedResult<BusinessLineDto>>
                {
                    Success = false,
                    Message = "Validation failed",
                    Errors = errors
                };
            }

            // v2 logic: you can add extra filtering, e.g., include active status
            var query = _businessLineRepository.FilterWithInclude(x =>
                (string.IsNullOrEmpty(request.queryParams.SearchText) || x.BusinesslineName.Contains(request.queryParams.SearchText))
                && x.IsActive==true // new in v2
            );

            var totalCount = query.Count();

            query = query.OrderByDescending(x => x.BusinesslineId)
                         .Skip((request.queryParams.PageNumber - 1) * request.queryParams.PageSize)
                         .Take(request.queryParams.PageSize);

            var dtos = _mapper.Map<List<BusinessLineDto>>(query);
            var pagedResult = new PagedResult<BusinessLineDto>(dtos, totalCount, request.queryParams.PageNumber, request.queryParams.PageSize);

            return new QueryResponse<PagedResult<BusinessLineDto>> { Data = pagedResult };
        }
    }
}
