using BlazorWebRTC_Application.Features.Results.UserResults;

namespace BlazorWebRTC_Application.Contracts
{
    public interface IUserRepository
    {
        Task<List<UserListItemResult>> GetUsersExceptAsync(Guid userId, CancellationToken cancellationToken);
    }
}