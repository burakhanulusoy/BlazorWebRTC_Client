using BlazorWebRTC_Application.Base;
using BlazorWebRTC_Application.Contracts;
using BlazorWebRTC_Application.Features.Queries.MessageQueries;
using BlazorWebRTC_Application.Features.Results.MessageResults;
using MediatR;

namespace BlazorWebRTC_Application.Features.Handlers.MessageHandlers
{
    public class GetMessagesQueryHandler(IMessageRepository _messageRepository,
                                         ICurrentUserService _currentUserService)
        : IRequestHandler<GetMessagesQuery, BaseResult<List<MessageResult>>>
    {
        private const int PageSize = 30;   // bir seferde kaç mesaj yüklensin

        public async Task<BaseResult<List<MessageResult>>> Handle(GetMessagesQuery request, CancellationToken cancellationToken)
        {
            var currentUserId = _currentUserService.UserId;
            if (currentUserId is null)
                return BaseResult<List<MessageResult>>.Fail("Oturum bulunamadı. Lütfen tekrar giriş yapın.");

            // Oda yoksa henüz hiç konuşulmamış → boş liste (hata değil)
            // Arkadaşlık kontrolü YOK: arkadaşlıktan çıkarılsa bile eski mesajlar okunabilsin (kararımız böyleydi)
            var roomId = await _messageRepository.GetRoomIdAsync(currentUserId.Value, request.FriendUserId, cancellationToken);
            if (roomId is null)
                return BaseResult<List<MessageResult>>.Success(new());

            // ASP.NET adresteki tarihi yerel saate çevirebiliyor; PostgreSQL ise UTC istiyor → UTC'ye çevir
            var beforeUtc = request.Before?.ToUniversalTime();

            var messages = await _messageRepository.GetMessagesAsync(roomId.Value, beforeUtc, PageSize, cancellationToken);

            return BaseResult<List<MessageResult>>.Success(messages);
        }
    }
}