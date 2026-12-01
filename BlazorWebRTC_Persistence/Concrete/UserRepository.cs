using BlazorWebRTC_Application.Contracts;
using BlazorWebRTC_Application.Enums;
using BlazorWebRTC_Application.Features.Results.UserResults;
using BlazorWebRTC_Domain.Entities;
using BlazorWebRTC_Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace BlazorWebRTC_Persistence.Concrete
{
    public class UserRepository(AppDbContext _context) : IUserRepository
    {
        public async Task<List<UserListItemResult>> GetUsersExceptAsync(Guid userId, CancellationToken cancellationToken)
        {
            // 1) Veritabanýndan her kullanýcý için iliþki bilgilerini TEK sorguda çek
            var users = await _context.Users
                .AsNoTracking()
                .Where(u => u.Id != userId)
                .OrderBy(u => u.UserName)
                .Select(u => new
                {
                    u.Id,
                    u.UserName,
                    u.FullName,
                    u.ProfileUrl,

                    // Arkadaþ mýyýz?
                    IsFriend = _context.UserFriends.Any(f => f.Users.Any(x => x.Id == userId)
                                                          && f.Users.Any(x => x.Id == u.Id)),

                    // Ben ona bekleyen istek göndermiþ miyim?
                    SentRequestId = _context.Requests
                        .Where(r => r.Status == RequestStatus.Pending
                                 && r.SenderUserId == userId && r.ReceiverUserId == u.Id)
                        .Select(r => (Guid?)r.Id)
                        .FirstOrDefault(),

                    // O bana bekleyen istek göndermiþ mi?
                    ReceivedRequestId = _context.Requests
                        .Where(r => r.Status == RequestStatus.Pending
                                 && r.SenderUserId == u.Id && r.ReceiverUserId == userId)
                        .Select(r => (Guid?)r.Id)
                        .FirstOrDefault()
                })
                .ToListAsync(cancellationToken);

            // 2) Bellekte duruma çevir
            return users.Select(u => new UserListItemResult(
                    u.Id,
                    u.UserName!,
                    u.FullName,
                    u.ProfileUrl,
                    u.IsFriend ? FriendshipStatus.Friends
                    : u.SentRequestId is not null ? FriendshipStatus.RequestSent
                    : u.ReceivedRequestId is not null ? FriendshipStatus.RequestReceived
                    : FriendshipStatus.None,
                    u.SentRequestId ?? u.ReceivedRequestId))
                .ToList();
        }
    }
}