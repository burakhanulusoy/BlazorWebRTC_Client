using BlazorWebRTC_Application.Features.Commands.UserCommands;
using FluentValidation;

namespace BlazorWebRTC_Application.Validators.UserValidators
{
    public class LoginUserCommandValidator : AbstractValidator<LoginUserCommand>
    {
        public LoginUserCommandValidator()
        {

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email boþ býrakýlamaz.")
                .EmailAddress().WithMessage("Email geçerli bir formatta olmalýdýr.");

            RuleFor(x => x.Password).NotEmpty().WithMessage("Password boþ býrakýlamaz.");



        }
    }
}
