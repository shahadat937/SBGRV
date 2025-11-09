using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.Executive;
using SBGRV.Application.Features.Executives.Requests.Queries;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Executives.Handlers.Queries
{
    public class GetExecutiveByIdRequestHandler : IRequestHandler<GetExecutiveByIdRequest, ExecutiveDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetExecutiveByIdRequestHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ExecutiveDto> Handle(GetExecutiveByIdRequest request, CancellationToken cancellationToken)
        {
            var executive = await _unitOfWork.Repository<Executive>().Get(request.ExecutiveId);
            return _mapper.Map<ExecutiveDto>(executive);
        }
    }
}
