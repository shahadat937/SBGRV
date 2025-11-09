using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.BloodGroup;
using SBGRV.Application.DTOS.Common.Validators;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Features.BloodGroups.Requests.Queries;
using SBGRV.Application.Models;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.BloodGroups.Handlers.Queries
{
    public class GetBloodGroupListRequestHandler : IRequestHandler<GetBloodGroupListRequest, PagedResult<BloodGroupDto>>
    {

        private readonly ISBGRVRepository<BloodGroup> _BloodGroupRepository;

        private readonly IMapper _mapper;

        public GetBloodGroupListRequestHandler(ISBGRVRepository<BloodGroup> BloodGroupRepository, IMapper mapper)
        {
            _BloodGroupRepository = BloodGroupRepository;
            _mapper = mapper;
        }

        public async Task<PagedResult<BloodGroupDto>> Handle(GetBloodGroupListRequest request, CancellationToken cancellationToken)
        {
            var validator = new QueryParamsValidator();
            var validationResult = await validator.ValidateAsync(request.QueryParams);

            if (validationResult.IsValid == false)
                throw new ValidationException(validationResult);

            IQueryable<BloodGroup> BloodGroups = _BloodGroupRepository.FilterWithInclude(x => (x.Name.Contains(request.QueryParams.SearchText) || String.IsNullOrEmpty(request.QueryParams.SearchText)));
            var totalCount = BloodGroups.Count();
            BloodGroups = BloodGroups.OrderByDescending(x => x.Id).Skip((request.QueryParams.PageNumber - 1) * request.QueryParams.PageSize).Take(request.QueryParams.PageSize);

            var BloodGroupDtos = _mapper.Map<List<BloodGroupDto>>(BloodGroups);
            var result = new PagedResult<BloodGroupDto>(BloodGroupDtos, totalCount, request.QueryParams.PageNumber, request.QueryParams.PageSize);

            return result;


        }
    }
}
