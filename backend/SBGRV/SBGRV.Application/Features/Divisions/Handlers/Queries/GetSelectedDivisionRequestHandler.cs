using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.Features.Divisions.Requests.Queries;
using SBGRV.Domain;
using SBGRV.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Divisions.Handlers.Queries
{
    public class GetSelectedDivisionRequestHandler : IRequestHandler<GetSelectedDivisionRequest, List<SelectedModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetSelectedDivisionRequestHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<SelectedModel>> Handle(GetSelectedDivisionRequest request, CancellationToken cancellationToken)
        {
            var divisions = await _unitOfWork.Repository<Division>().GetAll();

            return divisions
                .Where(d => d.IsActive == true)
                .Select(d => new SelectedModel
                {
                    Id = d.Id,
                    Name = d.Name
                })
                .ToList();
        }
    }
}
