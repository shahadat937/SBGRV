using AutoMapper;
using MediatR;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.Thana;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Features.Thanas.Requests.Queries;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Features.Thanas.Handlers.Queries
{
    public class GetThanaByIdRequestHandler : IRequestHandler<GetThanaByIdRequest, ThanaDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetThanaByIdRequestHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ThanaDto> Handle(GetThanaByIdRequest request, CancellationToken cancellationToken)
        {
            var thana = await _unitOfWork.Repository<Thana>().Get(request.Id);

            if (thana == null)
                throw new NotFoundException(nameof(Thana), request.Id);

            return _mapper.Map<ThanaDto>(thana);
        }
    }
}