using BlazorWebRTC_Application.Base;
using BlazorWebRTC_Application.Contracts;
using BlazorWebRTC_Application.Features.Queries.UserQueries;
using BlazorWebRTC_Application.Features.Results.UserResults;
using MediatR;

namespace BlazorWebRTC_Application.Features.Handlers.UserHandlers
{
    public class GetUsersQueryHandler(IUserRepository _userRepository,
                                      ICurrentUserService _currentUserService)
        : IRequestHandler<GetUsersQuery, BaseResult<List<UserListItemResult>>>
    {
        public async Task<BaseResult<List<UserListItemResult>>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
        {
            var currentUserId = _currentUserService.UserId;

            if (currentUserId is null)
                return BaseResult<List<UserListItemResult>>.Fail("Oturum bulunamadý. Lütfen tekrar giriþ yapýn.");

            var users = await _userRepository.GetUsersExceptAsync(currentUserId.Value, cancellationToken);

            return BaseResult<List<UserListItemResult>>.Success(users);
        }
    }
}