using AutoMapper;
using MediatR;
using TaskManagment.Application.Developers.Commands.EditDeveloper;
using TaskManagment.Domain.Aggregates.DeveloperAggregate;

namespace TaskManagment.Application.Developers.Commands.EditUserProfile
{
    public class EditUserprofileCommandHandler : IRequestHandler<EditUserProfileCommand, Unit>
    {
        private readonly IDeveloperRepository _developerRepository;

        public EditUserprofileCommandHandler(IDeveloperRepository developerRepository)
        {
            _developerRepository = developerRepository;
        }

        public async Task<Unit> Handle(EditUserProfileCommand request, CancellationToken cancellationToken)
        {
            var existingDeveloper = await _developerRepository.GetDeveloperByIdAsync(request.Id);
            var address = new Address(request.Street, request.City, request.State, request.Country, request.ZipCode);
            existingDeveloper.EditDeveloperProfile(request.Id, request.FirstName, request.LastName, request.Email,request.Password, address);
            await _developerRepository.EditDeveloperAsync(existingDeveloper);

            return Unit.Value;
        }
    }
}
