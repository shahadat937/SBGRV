using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.TourInfo;
using SBGRV.Application.Features.TourInfos.Requests.Queries;
using SBGRV.Application.Models;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.TourInfos.Handlers.Queries
{
    public class GetTourPlanListRequestHandler : IRequestHandler<GetTourPlanListRequest, PagedResult<TourPlanDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetTourPlanListRequestHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PagedResult<TourPlanDto>> Handle(GetTourPlanListRequest request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<TourInfo>().AsQueryable()
                      //  .Include(t => t.Party)
                        .Where(t => string.IsNullOrEmpty(request.QueryParams.SearchText)
                                    || t.AssignedUser!.Contains(request.QueryParams.SearchText)
                                    || t.TourStatus!.Contains(request.QueryParams.SearchText));

            var totalCount = await query.CountAsync(cancellationToken);

            var tourPlans = await query
                .OrderByDescending(t => t.TourId)
                .Skip((request.QueryParams.PageNumber - 1) * request.QueryParams.PageSize)
                .Take(request.QueryParams.PageSize)
                .ToListAsync(cancellationToken);

            var dto = _mapper.Map<List<TourPlanDto>>(tourPlans);

            return new PagedResult<TourPlanDto>(dto, totalCount, request.QueryParams.PageNumber, request.QueryParams.PageSize);
        }
    }
}
