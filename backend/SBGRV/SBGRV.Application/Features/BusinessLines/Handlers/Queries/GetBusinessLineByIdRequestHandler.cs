using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.BusinessLine;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Features.BusinessLines.Requests.Queries;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.BusinessLines.Handlers.Queries
{
    public class GetBusinessLineByIdRequestHandler
     : IRequestHandler<GetBusinessLineByIdRequest, BusinessLineDto>
    {
        private readonly ISBGRVRepository<BusinessLine> _businessLineRepository;
        private readonly IMapper _mapper;

        public GetBusinessLineByIdRequestHandler(
            ISBGRVRepository<BusinessLine> businessLineRepository,
            IMapper mapper)
        {
            _businessLineRepository = businessLineRepository;
            _mapper = mapper;
        }

        public async Task<BusinessLineDto> Handle(
            GetBusinessLineByIdRequest request,
            CancellationToken cancellationToken)
        {
            var businessLine = await _businessLineRepository.Get(request.BusinesslineId);

            if (businessLine == null)
                throw new NotFoundException(nameof(BusinessLine), request.BusinesslineId);

            return _mapper.Map<BusinessLineDto>(businessLine);
        }
    }


}
