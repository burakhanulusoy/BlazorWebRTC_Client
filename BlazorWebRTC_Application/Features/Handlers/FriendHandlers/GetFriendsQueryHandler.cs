using BlazorWebRTC_Application.Base;
using BlazorWebRTC_Application.Contracts;
using BlazorWebRTC_Application.Features.Queries.FriendQueries;
using BlazorWebRTC_Application.Features.Results.FriendResults;
using MediatR;

namespace BlazorWebRTC_Application.Features.Handlers.FriendHandlers
{
    public class GetFriendsQueryHandler(IFriendshipRepository _friendshipRepository,
                                        ICurrentUserService _currentUserService)
        : IRequestHandler<GetFriendsQuery, BaseResult<List<GetFriendsQueryResult>>>
    {
        public async Task<BaseResult<List<GetFriendsQueryResult>>> Handle(GetFriendsQuery request, CancellationToken cancellationToken)
        {
            var currentUserId = _currentUserService.UserId;
            if (currentUserId is null)
                return BaseResult<List<GetFriendsQueryResult>>.Fail("Oturum bulunamadý. Lütfen tekrar giriþ yapýn.");

            var friends = await _friendshipRepository.GetFriendsAsync(currentUserId.Value, cancellationToken);

            return BaseResult<List<GetFriendsQueryResult>>.Success(friends);
        }
    }
}