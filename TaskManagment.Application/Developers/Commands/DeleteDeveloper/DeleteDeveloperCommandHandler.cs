using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagment.Domain.Aggregates.DeveloperAggregate;

namespace TaskManagment.Application.Developers.Commands.DeleteDeveloper
{
    public class DeleteDeveloperCommandHandler : IRequestHandler<DeleteDeveloperCommand, Unit>
    {
        private readonly IMapper _mapper;
        private readonly IDeveloperRepository _developerRepository;

        public DeleteDeveloperCommandHandler(IDeveloperRepository developerRepository, IMapper mapper)
        {
            _developerRepository = developerRepository;
            _mapper = mapper;
        }

        public async Task<Unit> Handle(DeleteDeveloperCommand request, CancellationToken cancellationToken)
        {
            var developerToDelete = await _developerRepository.GetDeveloperByIdAsync(request.DeveloperId);
            developerToDelete.DeleteDeveloper(request.DeveloperId);
            await _developerRepository.DeleteDeveloperAsync(developerToDelete);
            return Unit.Value;
        }
    }
}
