using BlazorWebRTC_Application.Base;
using BlazorWebRTC_Application.Contracts;
using BlazorWebRTC_Application.Features.Commands.FriendCommands;
using MediatR;

namespace BlazorWebRTC_Application.Features.Handlers.FriendHandlers
{
    public class RemoveFriendCommandHandler(IFriendshipRepository _friendshipRepository,
                                            ICurrentUserService _currentUserService)
        : IRequestHandler<RemoveFriendCommand, BaseResult<bool>>
    {
        public async Task<BaseResult<bool>> Handle(RemoveFriendCommand request, CancellationToken cancellationToken)
        {
            var currentUserId = _currentUserService.UserId;
            if (currentUserId is null)
                return BaseResult<bool>.Fail("Oturum bulunamadý. Lütfen tekrar giriþ yapýn.");

            // 1) Kendini çýkaramaz
            if (currentUserId == request.FriendUserId)
                return BaseResult<bool>.Fail("Kendinizi arkadaþlýktan çýkaramazsýnýz.");

            // 2) Gerçekten arkadaþ mýyýz?
            var friendship = await _friendshipRepository.GetFriendshipAsync(currentUserId.Value, request.FriendUserId, cancellationToken);
            if (friendship is null)
                return BaseResult<bool>.Fail("Bu kullanýcýyla arkadaþ deðilsiniz.");

            // 3) Arkadaþlýðý sil
            await _friendshipRepository.RemoveFriendshipAsync(friendship, cancellationToken);

            return BaseResult<bool>.Success(true);
        }
    }
}