using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.Features.TourInfos.Requests.Queries;
using SBGRV.Domain;
using SBGRV.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.TourInfos.Handlers.Queries
{
    public class GetSelectedTourPlanListRequestHandler : IRequestHandler<GetSelectedTourPlanListRequest, List<SelectedModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetSelectedTourPlanListRequestHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<SelectedModel>> Handle(GetSelectedTourPlanListRequest request, CancellationToken cancellationToken)
        {
            var tourPlans = await _unitOfWork.Repository<TourInfo>().GetAll();

            return tourPlans
                .Where(t => t.TourStatus != null)
                .Select(t => new SelectedModel
                {
                    Id = t.TourId,
                    Name = t.TourDetails!
                })
                .ToList();
        }
    }
}
