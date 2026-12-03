using BlazorWebRTC_Application.Features.Commands.MessageCommands;
using FluentValidation;

namespace BlazorWebRTC_Application.Validators.MessageValidators
{
    public class SendMessageCommandValidator : AbstractValidator<SendMessageCommand>
    {
        public SendMessageCommandValidator()
        {
            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Boþ mesaj gönderilemez.")
                .MaximumLength(2000).WithMessage("Mesaj en fazla 2000 karakter olabilir.");   // DbContext'teki HasMaxLength(2000) ile ayný
        }
    }
}