using FluentValidation;

namespace TaskManagment.Application.Developers.Commands.UserLogin
{
    public class UserLoginValidator : AbstractValidator<LoginCommand>
    {
        public UserLoginValidator()
        {
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.");

            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("User Name is required.");
        }
    }
}
