using MediatR;
using TaskManagment.Domain.Aggregates.DeveloperAggregate;

namespace TaskManagment.Application.Developers.Commands.CreateDeveloper
{
    public class CreateDeveloperCommandHandler : IRequestHandler<CreateDeveloperCommand, Unit>
    {
        private readonly IDeveloperRepository _developerRepository;

        public CreateDeveloperCommandHandler(IDeveloperRepository developerRepository)
        {
            _developerRepository = developerRepository;
        }

        public async Task<Unit> Handle(CreateDeveloperCommand request, CancellationToken cancellationToken)
        {
            var address = new Address(request.Street, request.City, request.State, request.Country, request.ZipCode);
            var developerToCreate = new Developer(request.DeveloperId, request?.FirstName, request?.LastName, request?.Email, request?.UserName, request?.Password, address);
            await _developerRepository.CreateDeveloperAsync(developerToCreate);

            return Unit.Value;
        }
    }
}
