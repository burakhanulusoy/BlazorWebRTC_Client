using BlazorWebRTC_Application.Base;
using BlazorWebRTC_Application.Contracts;
using BlazorWebRTC_Application.Features.Commands.FriendRequestCommands;
using BlazorWebRTC_Domain.Entities;
using MediatR;

namespace BlazorWebRTC_Application.Features.Handlers.FriendRequestHandlers
{
    public class AcceptFriendRequestCommandHandler(IFriendshipRepository _friendshipRepository,
                                                   ICurrentUserService _currentUserService)
        : IRequestHandler<AcceptFriendRequestCommand, BaseResult<bool>>
    {
        public async Task<BaseResult<bool>> Handle(AcceptFriendRequestCommand request, CancellationToken cancellationToken)
        {
            var currentUserId = _currentUserService.UserId;
            if (currentUserId is null)
                return BaseResult<bool>.Fail("Oturum bulunamadý. Lütfen tekrar giriþ yapýn.");

            // 1) Ýstek var mý?
            var friendRequest = await _friendshipRepository.GetRequestByIdAsync(request.RequestId, cancellationToken);
            if (friendRequest is null)
                return BaseResult<bool>.Fail("Arkadaþlýk isteði bulunamadý.");

            // 2) Bu istek bana mý gelmiþ? (baþkasýnýn isteðini kabul edemez)
            if (friendRequest.ReceiverUserId != currentUserId)
                return BaseResult<bool>.Fail("Bu isteði yanýtlama yetkiniz yok.");

            // 3) Hâlâ bekliyor mu?
            if (friendRequest.Status != RequestStatus.Pending)
                return BaseResult<bool>.Fail("Bu istek daha önce yanýtlanmýþ.");

            // 4) Kabul et (durum + arkadaþlýk kaydý)
            await _friendshipRepository.AcceptRequestAsync(friendRequest, cancellationToken);

            return BaseResult<bool>.Success(true);
        }
    }
}