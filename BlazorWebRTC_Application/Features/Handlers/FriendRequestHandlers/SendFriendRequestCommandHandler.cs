using BlazorWebRTC_Application.Base;
using BlazorWebRTC_Application.Contracts;
using BlazorWebRTC_Application.Features.Commands.FriendRequestCommands;
using BlazorWebRTC_Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace BlazorWebRTC_Application.Features.Handlers.FriendRequestHandlers
{
    public class SendFriendRequestCommandHandler(IFriendshipRepository _friendshipRepository,
                                                 ICurrentUserService _currentUserService,
                                                 UserManager<AppUser> _userManager)
        : IRequestHandler<SendFriendRequestCommand, BaseResult<Guid>>
    {
        public async Task<BaseResult<Guid>> Handle(SendFriendRequestCommand request, CancellationToken cancellationToken)
        {
            // Ýsteði gönderen: token'daki kullanýcý
            var senderUserId = _currentUserService.UserId;
            if (senderUserId is null)
                return BaseResult<Guid>.Fail("Oturum bulunamadý. Lütfen tekrar giriþ yapýn.");

            var receiverUserId = request.ReceiverUserId!.Value;

            // 1) Kendine istek gönderemez
            if (senderUserId == receiverUserId)
                return BaseResult<Guid>.Fail("Kendinize arkadaþlýk isteði gönderemezsiniz.");

            // 2) Alýcý var mý?
            var receiver = await _userManager.FindByIdAsync(receiverUserId.ToString());
            if (receiver is null)
                return BaseResult<Guid>.Fail("Kullanýcý bulunamadý.");

            // 3) Zaten arkadaþlar mý?
            if (await _friendshipRepository.AreFriendsAsync(senderUserId.Value, receiverUserId, cancellationToken))
                return BaseResult<Guid>.Fail("Bu kullanýcýyla zaten arkadaþsýnýz.");

            // 4) Aralarýnda bekleyen bir istek var mý? (iki yönde de bakýlýr)
            if (await _friendshipRepository.HasPendingRequestBetweenAsync(senderUserId.Value, receiverUserId, cancellationToken))
                return BaseResult<Guid>.Fail("Bu kullanýcýyla aranýzda bekleyen bir arkadaþlýk isteði zaten var.");

            // 5) Ýsteði oluþtur
            var friendRequest = new Request
            {
                SenderUserId = senderUserId.Value,
                ReceiverUserId = receiverUserId,
                Status = RequestStatus.Pending
            };

            await _friendshipRepository.AddRequestAsync(friendRequest, cancellationToken);

            return BaseResult<Guid>.Success(friendRequest.Id);
        }
    }
}