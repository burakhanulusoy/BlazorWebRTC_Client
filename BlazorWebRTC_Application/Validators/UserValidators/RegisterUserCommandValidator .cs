using BlazorWebRTC_Application.Features.Commands.UserCommands;
using FluentValidation;

namespace BlazorWebRTC_Application.Features.Validators.UserValidators
{
    public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserCommandValidator()
        {
            RuleFor(x => x.Username).NotEmpty().WithMessage("Kullanýcý adý boþ olamaz.")
                                    .MinimumLength(3).WithMessage("Kullanýcý adý en az 3 karakter olmalý.");

            RuleFor(x => x.Email).NotEmpty().WithMessage("E-posta boþ olamaz.")
                                 .EmailAddress().WithMessage("Geçerli bir e-posta girin.");

            RuleFor(x => x.FullName).NotEmpty().WithMessage("Ad soyad boþ olamaz.");

            RuleFor(x => x.Password).NotEmpty().WithMessage("Þifre boþ olamaz.")
                                    .MinimumLength(6).WithMessage("Þifre en az 6 karakter olmalý.");

            RuleFor(x => x.ConfirmPassword).Equal(x => x.Password).WithMessage("Þifreler eþleþmiyor.");

            RuleFor(x => x.ProfilePicture)
      .Must(file => file is null || file.Length > 0).WithMessage("Profil resmi boþ olamaz.")
      .Must(file => file is null || file.Length <= 5 * 1024 * 1024).WithMessage("Profil resmi en fazla 5 MB olabilir.")
      .Must(file => file is null || file.ContentType.StartsWith("image/")).WithMessage("Profil resmi bir resim dosyasý olmalýdýr.");
        }
    }
}