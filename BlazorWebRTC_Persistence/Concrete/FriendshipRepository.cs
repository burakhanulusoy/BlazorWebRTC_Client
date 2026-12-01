using BlazorWebRTC_Application.Contracts;
using BlazorWebRTC_Application.Features.Results.FriendRequestResults;
using BlazorWebRTC_Domain.Entities;
using BlazorWebRTC_Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace BlazorWebRTC_Persistence.Concrete
{
    public class FriendshipRepository(AppDbContext _context) : IFriendshipRepository
    {
        // Ýki kullanýcýnýn da içinde olduðu bir UserFriend kaydý var mý?
        public Task<bool> AreFriendsAsync(Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken)
        {
            return _context.UserFriends
                .AnyAsync(f => f.Users.Any(u => u.Id == firstUserId)
                            && f.Users.Any(u => u.Id == secondUserId), cancellationToken);
        }




        // A ? B ya da B ? A yönünde bekleyen istek var mý?
        public Task<bool> HasPendingRequestBetweenAsync(Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken)
        {
            return _context.Requests
                .AnyAsync(r => r.Status == RequestStatus.Pending &&
                              ((r.SenderUserId == firstUserId && r.ReceiverUserId == secondUserId) ||
                               (r.SenderUserId == secondUserId && r.ReceiverUserId == firstUserId)),
                          cancellationToken);
        }

        public async Task AddRequestAsync(Request request, CancellationToken cancellationToken)
        {
            await _context.Requests.AddAsync(request, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }



        // Bana gönderilmiþ ve hâlâ bekleyen istekler, en yenisi en üstte
        public async Task<List<GetIncomingFriendRequestsQueryResult>> GetIncomingPendingRequestsAsync(Guid receiverUserId, CancellationToken cancellationToken)
        {
            return await _context.Requests
                .AsNoTracking()
                .Where(r => r.ReceiverUserId == receiverUserId           // alýcý benim
                         && r.Status == RequestStatus.Pending)           // ve henüz cevaplanmamýþ
                .OrderByDescending(r => r.CreatedAt)                     // en yeni istek en üstte
                .Select(r => new GetIncomingFriendRequestsQueryResult(
                    r.Id,
                    r.SenderUserId,
                    r.SenderUser.UserName!,                              // gönderenin bilgileri
                    r.SenderUser.FullName,                               // (EF otomatik JOIN yapar, Include gerekmez)
                    r.SenderUser.ProfileUrl,
                    r.CreatedAt))
                .ToListAsync(cancellationToken);
        }



        // Ýsteði getir (AsNoTracking yok, çünkü üzerinde deðiþiklik yapacaðýz)
        public Task<Request?> GetRequestByIdAsync(Guid requestId, CancellationToken cancellationToken)
        {
            return _context.Requests.FirstOrDefaultAsync(r => r.Id == requestId, cancellationToken);
        }

        // Kabul: istek "Accepted" olur + iki kiþi arasýnda arkadaþlýk kaydý oluþur
        public async Task AcceptRequestAsync(Request request, CancellationToken cancellationToken)
        {
            request.Status = RequestStatus.Accepted;

            // Arkadaþlýða eklenecek iki kullanýcýyý getir (gönderen + alýcý)
            var users = await _context.Users
                .Where(u => u.Id == request.SenderUserId || u.Id == request.ReceiverUserId)
                .ToListAsync(cancellationToken);

            var friendship = new UserFriend { Users = users };
            await _context.UserFriends.AddAsync(friendship, cancellationToken);

            // Tek SaveChanges = ya ikisi birden kaydedilir ya hiçbiri
            await _context.SaveChangesAsync(cancellationToken);
        }

        // Ret: sadece durum "Denied" olur
        public async Task RejectRequestAsync(Request request, CancellationToken cancellationToken)
        {
            request.Status = RequestStatus.Denied;
            await _context.SaveChangesAsync(cancellationToken);
        }



    }
}