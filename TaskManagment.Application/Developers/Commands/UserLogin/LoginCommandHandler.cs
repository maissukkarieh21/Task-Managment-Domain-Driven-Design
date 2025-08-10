using AutoMapper;
using MediatR;
using TaskManagment.Domain.Aggregates.DeveloperAggregate;

namespace TaskManagment.Application.Developers.Commands.UserLogin
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, string?>
    {
        private readonly IDeveloperRepository _developerRepository;

        public LoginCommandHandler(IDeveloperRepository developerRepository)
        {
            _developerRepository = developerRepository;
        }

        public async Task<string?> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            return await _developerRepository.AuthenticateAsync(request.UserName, request.Password);
        }
    }
}
