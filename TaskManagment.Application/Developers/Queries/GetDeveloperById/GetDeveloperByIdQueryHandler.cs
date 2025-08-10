using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagment.Domain.Aggregates.DeveloperAggregate;

namespace TaskManagment.Application.Developers.Queries.GetDeveloperById
{
    public class GetDeveloperByIdQueryHandler : IRequestHandler<GetDeveloperByIdQuery, GetDeveloperByIdDto>
    {
        private readonly IMapper _mapper;
        private readonly IDeveloperRepository _developerRepository;

        public GetDeveloperByIdQueryHandler(IDeveloperRepository developerRepository, IMapper mapper)
        {
            _developerRepository = developerRepository;
            _mapper = mapper;
        }

        public async Task<GetDeveloperByIdDto> Handle(GetDeveloperByIdQuery request, CancellationToken cancellationToken)
        {
            var developer = await _developerRepository.GetDeveloperByIdAsync(request.DeveloperId);

            var data = _mapper.Map<GetDeveloperByIdDto>(developer);

            return data;
        }
    }
}
