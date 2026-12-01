using BlazorWebRTC_Application.Base;
using BlazorWebRTC_Application.Contracts;
using BlazorWebRTC_Application.Features.Queries.FriendRequestQueries;
using BlazorWebRTC_Application.Features.Results.FriendRequestResults;
using MediatR;

namespace BlazorWebRTC_Application.Features.Handlers.FriendRequestHandlers
{
    public class GetOutgoingFriendRequestsQueryHandler(IFriendshipRepository _friendshipRepository,
                                                       ICurrentUserService _currentUserService)
        : IRequestHandler<GetOutgoingFriendRequestsQuery, BaseResult<List<GetOutgoingFriendRequestsQueryResult>>>
    {
        public async Task<BaseResult<List<GetOutgoingFriendRequestsQueryResult>>> Handle(GetOutgoingFriendRequestsQuery request, CancellationToken cancellationToken)
        {
            // Giriþ yapan kiþi = isteklerin göndereni
            var currentUserId = _currentUserService.UserId;
            if (currentUserId is null)
                return BaseResult<List<GetOutgoingFriendRequestsQueryResult>>.Fail("Oturum bulunamadý. Lütfen tekrar giriþ yapýn.");

            var requests = await _friendshipRepository.GetOutgoingPendingRequestsAsync(currentUserId.Value, cancellationToken);

            return BaseResult<List<GetOutgoingFriendRequestsQueryResult>>.Success(requests);
        }
    }
}