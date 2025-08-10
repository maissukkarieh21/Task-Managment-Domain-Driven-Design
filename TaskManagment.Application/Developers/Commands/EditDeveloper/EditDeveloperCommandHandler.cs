
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagment.Domain.Aggregates.DeveloperAggregate;

namespace TaskManagment.Application.Developers.Commands.EditDeveloper
{
    public class EditDeveloperCommandHandler : IRequestHandler<EditDeveloperCommand, Unit>
    {
        private readonly IMapper _mapper;
        private readonly IDeveloperRepository _developerRepository;

        public EditDeveloperCommandHandler(IDeveloperRepository developerRepository, IMapper mapper)
        {
            _developerRepository = developerRepository;
            _mapper = mapper;
        }

        public async Task<Unit> Handle(EditDeveloperCommand request, CancellationToken cancellationToken)
        {
            var existingDeveloper = await _developerRepository.GetDeveloperByIdAsync(request.Id);
            var address = new Address(request.Street, request.City, request.State, request.Country, request.ZipCode);
            existingDeveloper.EditDeveloperInfo(request.Id, request.FirstName, request.LastName, request.Email, address);
            await _developerRepository.EditDeveloperAsync(existingDeveloper);

            return Unit.Value;
        }
    }
}
