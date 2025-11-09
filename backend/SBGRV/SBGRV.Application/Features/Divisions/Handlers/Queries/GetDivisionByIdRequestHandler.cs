using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.Division;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Features.Divisions.Requests.Queries;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Divisions.Handlers.Queries
{
    public class GetDivisionByIdRequestHandler : IRequestHandler<GetDivisionByIdRequest, DivisionDto>
    {
        private readonly ISBGRVRepository<Division> _repository;
        private readonly IMapper _mapper;

        public GetDivisionByIdRequestHandler(ISBGRVRepository<Division> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<DivisionDto> Handle(GetDivisionByIdRequest request, CancellationToken cancellationToken)
        {
            var division = await _repository.Get(request.Id);
            if (division == null)
                throw new NotFoundException(nameof(Division), request.Id);

            return _mapper.Map<DivisionDto>(division);
        }
    }
}
