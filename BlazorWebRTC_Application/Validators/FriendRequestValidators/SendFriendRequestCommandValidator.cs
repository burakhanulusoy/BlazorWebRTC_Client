using BlazorWebRTC_Application.Features.Commands.FriendRequestCommands;
using FluentValidation;

namespace BlazorWebRTC_Application.Validators.FriendRequestValidators
{
    public class SendFriendRequestCommandValidator : AbstractValidator<SendFriendRequestCommand>
    {
        public SendFriendRequestCommandValidator()
        {
            RuleFor(x => x.ReceiverUserId)
                .NotEmpty().WithMessage("Ýstek gönderilecek kullanýcý seçilmelidir.");
        }
    }
}