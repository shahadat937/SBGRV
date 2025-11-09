using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.Executive;
using SBGRV.Application.Features.Executives.Requests.Queries;
using SBGRV.Application.Models;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Executives.Handlers.Queries
{
    public class GetExecutiveListRequestHandler : IRequestHandler<GetExecutiveListRequest, PagedResult<ExecutiveDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetExecutiveListRequestHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PagedResult<ExecutiveDto>> Handle(GetExecutiveListRequest request, CancellationToken cancellationToken)
        {
            IQueryable<Executive> executives = _unitOfWork.Repository<Executive>().AsQueryable();

            if (!string.IsNullOrEmpty(request.QueryParams.SearchText))
            {
                executives = executives.Where(x => x.ExecutiveName.Contains(request.QueryParams.SearchText));
            }

            var totalCount = executives.Count();
            executives = executives
                .OrderByDescending(x => x.ExecutiveId)
                .Skip((request.QueryParams.PageNumber - 1) * request.QueryParams.PageSize)
                .Take(request.QueryParams.PageSize);

            var executiveDtos = _mapper.Map<List<ExecutiveDto>>(executives.ToList());

            return new PagedResult<ExecutiveDto>(executiveDtos, totalCount, request.QueryParams.PageNumber, request.QueryParams.PageSize);
        }
    }
}
