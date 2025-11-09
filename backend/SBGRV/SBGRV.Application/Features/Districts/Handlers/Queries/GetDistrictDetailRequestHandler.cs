using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.District;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Features.Districts.Requests.Queries;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Districts.Handlers.Queries
{
    public class GetDistrictDetailRequestHandler : IRequestHandler<GetDistrictDetailRequest, DistrictDto>
    {
        private readonly ISBGRVRepository<District> _repository;
        private readonly IMapper _mapper;

        public GetDistrictDetailRequestHandler(ISBGRVRepository<District> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<DistrictDto> Handle(GetDistrictDetailRequest request, CancellationToken cancellationToken)
        {
            var district = await _repository.Get(request.Id);
            if (district == null)
                throw new NotFoundException(nameof(District), request.Id);

            return _mapper.Map<DistrictDto>(district);
        }
    }
}
