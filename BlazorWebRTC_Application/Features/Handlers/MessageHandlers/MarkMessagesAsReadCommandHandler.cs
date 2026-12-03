using BlazorWebRTC_Application.Base;
using BlazorWebRTC_Application.Contracts;
using BlazorWebRTC_Application.Features.Commands.MessageCommands;
using MediatR;

namespace BlazorWebRTC_Application.Features.Handlers.MessageHandlers
{
    public class MarkMessagesAsReadCommandHandler(IMessageRepository _messageRepository,
                                                  ICurrentUserService _currentUserService,
                                                  IChatNotifier _chatNotifier)
        : IRequestHandler<MarkMessagesAsReadCommand, BaseResult<bool>>
    {
        public async Task<BaseResult<bool>> Handle(MarkMessagesAsReadCommand request, CancellationToken cancellationToken)
        {
            // Okuyan = token'daki kullanýcý
            var readerUserId = _currentUserService.UserId;
            if (readerUserId is null)
                return BaseResult<bool>.Fail("Oturum bulunamadý. Lütfen tekrar giriþ yapýn.");

            // Oda yoksa okunacak mesaj da yok
            var roomId = await _messageRepository.GetRoomIdAsync(readerUserId.Value, request.FriendUserId, cancellationToken);
            if (roomId is null)
                return BaseResult<bool>.Success(true);

            var readAt = await _messageRepository.MarkAsReadAsync(roomId.Value, readerUserId.Value, cancellationToken);

            // Gerçekten yeni okunan mesaj varsa, mesajlarý gönderen arkadaþa "okundu" bilgisini ilet
            if (readAt is not null)
                await _chatNotifier.NotifyMessagesReadAsync(request.FriendUserId, readerUserId.Value, readAt.Value);

            return BaseResult<bool>.Success(true);
        }
    }
}