using BlazorWebRTC_Application.Base;
using BlazorWebRTC_Application.Contracts;
using BlazorWebRTC_Application.Features.Queries.FriendRequestQueries;
using BlazorWebRTC_Application.Features.Results.FriendRequestResults;
using MediatR;

namespace BlazorWebRTC_Application.Features.Handlers.FriendRequestHandlers
{
    public class GetIncomingFriendRequestsQueryHandler(IFriendshipRepository _friendshipRepository,
                                                       ICurrentUserService _currentUserService)
        : IRequestHandler<GetIncomingFriendRequestsQuery, BaseResult<List<GetIncomingFriendRequestsQueryResult>>>
    {
        public async Task<BaseResult<List<GetIncomingFriendRequestsQueryResult>>> Handle(GetIncomingFriendRequestsQuery request, CancellationToken cancellationToken)
        {
            // Giriþ yapan kiþi = isteklerin alýcýsý
            var currentUserId = _currentUserService.UserId;
            if (currentUserId is null)
                return BaseResult<List<GetIncomingFriendRequestsQueryResult>>.Fail("Oturum bulunamadý. Lütfen tekrar giriþ yapýn.");

            var requests = await _friendshipRepository.GetIncomingPendingRequestsAsync(currentUserId.Value, cancellationToken);

            return BaseResult<List<GetIncomingFriendRequestsQueryResult>>.Success(requests);
        }
    }
}