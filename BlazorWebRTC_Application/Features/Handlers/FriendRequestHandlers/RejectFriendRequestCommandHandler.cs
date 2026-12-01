using BlazorWebRTC_Application.Base;
using BlazorWebRTC_Application.Contracts;
using BlazorWebRTC_Application.Features.Commands.FriendRequestCommands;
using BlazorWebRTC_Domain.Entities;
using MediatR;

namespace BlazorWebRTC_Application.Features.Handlers.FriendRequestHandlers
{
    public class RejectFriendRequestCommandHandler(IFriendshipRepository _friendshipRepository,
                                                   ICurrentUserService _currentUserService)
        : IRequestHandler<RejectFriendRequestCommand, BaseResult<bool>>
    {
        public async Task<BaseResult<bool>> Handle(RejectFriendRequestCommand request, CancellationToken cancellationToken)
        {
            var currentUserId = _currentUserService.UserId;
            if (currentUserId is null)
                return BaseResult<bool>.Fail("Oturum bulunamadý. Lütfen tekrar giriþ yapýn.");

            var friendRequest = await _friendshipRepository.GetRequestByIdAsync(request.RequestId, cancellationToken);
            if (friendRequest is null)
                return BaseResult<bool>.Fail("Arkadaþlýk isteði bulunamadý.");

            if (friendRequest.ReceiverUserId != currentUserId)
                return BaseResult<bool>.Fail("Bu isteði yanýtlama yetkiniz yok.");

            if (friendRequest.Status != RequestStatus.Pending)
                return BaseResult<bool>.Fail("Bu istek daha önce yanýtlanmýþ.");

            await _friendshipRepository.RejectRequestAsync(friendRequest, cancellationToken);

            return BaseResult<bool>.Success(true);
        }
    }
}