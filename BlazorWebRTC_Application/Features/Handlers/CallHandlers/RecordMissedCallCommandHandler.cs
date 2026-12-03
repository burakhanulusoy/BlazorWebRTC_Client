using BlazorWebRTC_Application.Contracts;
using BlazorWebRTC_Application.Features.Commands.CallCommands;
using MediatR;

namespace BlazorWebRTC_Application.Features.Handlers.CallHandlers
{
    public class RecordMissedCallCommandHandler(IMessageRepository _messageRepository,
                                                IChatNotifier _chatNotifier)
        : IRequestHandler<RecordMissedCallCommand>
    {
        public async Task Handle(RecordMissedCallCommand request, CancellationToken cancellationToken)
        {
            // 1) Ýki kiþi arasýndaki oda (yoksa oluþtur). Normal mesaj göndermeyle ayný mantýk.
            var roomId = await _messageRepository.GetRoomIdAsync(request.CallerId, request.CalleeId, cancellationToken)
                         ?? await _messageRepository.CreateRoomAsync(request.CallerId, request.CalleeId, cancellationToken);

            // 2) Arayanýn adýna "cevapsýz arama" mesajý kaydet
            var message = await _messageRepository.AddMessageAsync(roomId, request.CallerId, CallMessages.MissedCall, cancellationToken);

            // 3) Arananýn ekranýna normal mesaj gibi ilet.
            //    Client'taki bildirim sistemi (ses, bildirim kutusu, rozet, sohbet listesi) kendiliðinden çalýþýr.
            await _chatNotifier.NotifyMessageAsync(request.CalleeId, message);
        }
    }
}