using BlazorWebRTC_Application.Base;
using BlazorWebRTC_Application.Contracts;
using BlazorWebRTC_Application.Features.Commands.MessageCommands;
using BlazorWebRTC_Application.Features.Results.MessageResults;
using MediatR;

namespace BlazorWebRTC_Application.Features.Handlers.MessageHandlers
{
    public class SendMessageCommandHandler(IMessageRepository _messageRepository,
                                           IFriendshipRepository _friendshipRepository,
                                           ICurrentUserService _currentUserService,
                                           IChatNotifier _chatNotifier)
        : IRequestHandler<SendMessageCommand, BaseResult<MessageResult>>
    {
        public async Task<BaseResult<MessageResult>> Handle(SendMessageCommand request, CancellationToken cancellationToken)
        {
            // Gönderen HER ZAMAN token'dan (hocanýn kodundaki gibi body'den deðil!)
            var senderUserId = _currentUserService.UserId;
            if (senderUserId is null)
                return BaseResult<MessageResult>.Fail("Oturum bulunamadý. Lütfen tekrar giriþ yapýn.");

            // 1) Kendine mesaj atamaz
            if (senderUserId == request.ReceiverUserId)
                return BaseResult<MessageResult>.Fail("Kendinize mesaj gönderemezsiniz.");

            // 2) Sadece arkadaþlar mesajlaþabilir
            if (!await _friendshipRepository.AreFriendsAsync(senderUserId.Value, request.ReceiverUserId, cancellationToken))
                return BaseResult<MessageResult>.Fail("Sadece arkadaþlarýnýza mesaj gönderebilirsiniz.");

            // 3) Oda var mý? Yoksa oluþtur (ilk mesaj)
            var roomId = await _messageRepository.GetRoomIdAsync(senderUserId.Value, request.ReceiverUserId, cancellationToken)
                         ?? await _messageRepository.CreateRoomAsync(senderUserId.Value, request.ReceiverUserId, cancellationToken);

            // 4) Mesajý kaydet (baþtaki/sondaki boþluklarý temizleyerek)
            var message = await _messageRepository.AddMessageAsync(roomId, senderUserId.Value, request.Content!.Trim(), cancellationToken);

            // 5) Alýcýya ANINDA ilet (çevrimdýþýysa sorun deðil, mesaj kaydedildi, sohbeti açýnca görecek)
            await _chatNotifier.NotifyMessageAsync(request.ReceiverUserId, message);

            // 6) Gönderene kaydedilmiþ mesajý dön (ekranýna ekleyecek)
            return BaseResult<MessageResult>.Success(message);
        }
    }
}