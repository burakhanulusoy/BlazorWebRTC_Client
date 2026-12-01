using BlazorWebRTC_Application.Contracts;
using BlazorWebRTC_Application.Features.Results.UserResults;
using BlazorWebRTC_Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace BlazorWebRTC_Persistence.Concrete
{
    public class UserRepository(AppDbContext _context) : IUserRepository
    {
        public async Task<List<UserListItemResult>> GetUsersExceptAsync(Guid userId, CancellationToken cancellationToken)
        {
            return await _context.Users
                .AsNoTracking()
                .Where(u => u.Id != userId)
                .OrderBy(u => u.UserName)
                .Select(u => new UserListItemResult(u.Id, u.UserName!, u.FullName, u.ProfileUrl))
                .ToListAsync(cancellationToken);
        }
    }
}