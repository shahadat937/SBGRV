using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.ComfirmLatitudeLongitude;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Features.ComfirmLatitudeLongitudes.Requests.Queries;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.ComfirmLatitudeLongitudes.Handlers.Queries
{
    public class GetComfirmLatitudeLongitudeByIdRequestHandler : IRequestHandler<GetComfirmLatitudeLongitudeByIdRequest, ComfirmLatitudeLongitudeDto>
    {
        private readonly ISBGRVRepository<ComfirmLatitudeLongitude> _repository;
        private readonly IMapper _mapper;

        public GetComfirmLatitudeLongitudeByIdRequestHandler(ISBGRVRepository<ComfirmLatitudeLongitude> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ComfirmLatitudeLongitudeDto> Handle(GetComfirmLatitudeLongitudeByIdRequest request, CancellationToken cancellationToken)
        {
            var entity = await _repository.Get(request.Id);

            if (entity == null)
                throw new NotFoundException(nameof(ComfirmLatitudeLongitude), request.Id);

            var dto = _mapper.Map<ComfirmLatitudeLongitudeDto>(entity);
            return dto;
        }
    }
}
