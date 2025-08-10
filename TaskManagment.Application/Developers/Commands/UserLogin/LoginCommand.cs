using MediatR;

namespace TaskManagment.Application.Developers.Commands.UserLogin
{
    public class LoginCommand : IRequest<string?>
    {
        public string? UserName { get; set; }
        public string? Password { get; set; }
    }
}
