using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.TourInfo;
using SBGRV.Application.Features.TourInfos.Requests.Queries;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.TourInfos.Handlers.Queries
{
    public class GetTourPlanByIdRequestHandler : IRequestHandler<GetTourPlanByIdRequest, TourPlanDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetTourPlanByIdRequestHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<TourPlanDto> Handle(GetTourPlanByIdRequest request, CancellationToken cancellationToken)
        {
            var tourPlan = await _unitOfWork.Repository<TourInfo>()
                .AsQueryable()
               // .Include(t => t.Party) // Include related Party if needed
                .FirstOrDefaultAsync(t => t.TourId == request.TourId, cancellationToken);

            if (tourPlan == null)
                return null!;

            return _mapper.Map<TourPlanDto>(tourPlan);
        }
    }
}
