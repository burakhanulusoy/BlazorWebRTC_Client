using BlazorWebRTC_Application.Base;
using BlazorWebRTC_Application.Contracts;
using BlazorWebRTC_Application.Features.Commands.FriendRequestCommands;
using BlazorWebRTC_Domain.Entities;
using MediatR;

namespace BlazorWebRTC_Application.Features.Handlers.FriendRequestHandlers
{
    public class CancelFriendRequestCommandHandler(IFriendshipRepository _friendshipRepository,
                                                   ICurrentUserService _currentUserService)
        : IRequestHandler<CancelFriendRequestCommand, BaseResult<bool>>
    {
        public async Task<BaseResult<bool>> Handle(CancelFriendRequestCommand request, CancellationToken cancellationToken)
        {
            var currentUserId = _currentUserService.UserId;
            if (currentUserId is null)
                return BaseResult<bool>.Fail("Oturum bulunamadý. Lütfen tekrar giriþ yapýn.");

            // 1) Ýstek var mý?
            var friendRequest = await _friendshipRepository.GetRequestByIdAsync(request.RequestId, cancellationToken);
            if (friendRequest is null)
                return BaseResult<bool>.Fail("Arkadaþlýk isteði bulunamadý.");

            // 2) Bu isteði ben mi göndermiþim? (baþkasýnýn isteðini geri çekemez)
            if (friendRequest.SenderUserId != currentUserId)
                return BaseResult<bool>.Fail("Bu isteði geri çekme yetkiniz yok.");

            // 3) Hâlâ bekliyor mu?
            if (friendRequest.Status != RequestStatus.Pending)
                return BaseResult<bool>.Fail("Bu istek yanýtlandýðý için geri çekilemez.");

            // 4) Geri çek (sil)
            await _friendshipRepository.CancelRequestAsync(friendRequest, cancellationToken);

            return BaseResult<bool>.Success(true);
        }
    }
}