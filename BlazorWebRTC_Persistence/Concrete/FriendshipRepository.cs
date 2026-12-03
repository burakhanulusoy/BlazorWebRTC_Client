using BlazorWebRTC_Application.Contracts;
using BlazorWebRTC_Application.Features.Results.FriendRequestResults;
using BlazorWebRTC_Application.Features.Results.FriendResults;
using BlazorWebRTC_Domain.Entities;
using BlazorWebRTC_Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace BlazorWebRTC_Persistence.Concrete
{
    public class FriendshipRepository(AppDbContext _context) : IFriendshipRepository
    {
        // İki kullanıcının da içinde olduğu bir UserFriend kaydı var mı?
        public Task<bool> AreFriendsAsync(Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken)
        {
            return _context.UserFriends
                .AnyAsync(f => f.Users.Any(u => u.Id == firstUserId)
                            && f.Users.Any(u => u.Id == secondUserId), cancellationToken);
        }




        // A ? B ya da B ? A yönünde bekleyen istek var mı?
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



        // Bana gönderilmiş ve hâlâ bekleyen istekler, en yenisi en üstte
        public async Task<List<GetIncomingFriendRequestsQueryResult>> GetIncomingPendingRequestsAsync(Guid receiverUserId, CancellationToken cancellationToken)
        {
            return await _context.Requests
                .AsNoTracking()
                .Where(r => r.ReceiverUserId == receiverUserId           // alıcı benim
                         && r.Status == RequestStatus.Pending)           // ve henüz cevaplanmamış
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



        // İsteği getir (AsNoTracking yok, çünkü üzerinde değişiklik yapacağız)
        public Task<Request?> GetRequestByIdAsync(Guid requestId, CancellationToken cancellationToken)
        {
            return _context.Requests.FirstOrDefaultAsync(r => r.Id == requestId, cancellationToken);
        }

        // Kabul: istek "Accepted" olur + iki kişi arasında arkadaşlık kaydı oluşur
        public async Task AcceptRequestAsync(Request request, CancellationToken cancellationToken)
        {
            request.Status = RequestStatus.Accepted;

            // Arkadaşlığa eklenecek iki kullanıcıyı getir (gönderen + alıcı)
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

        // Benim gönderdiğim ve hâlâ bekleyen istekler, en yenisi en üstte
        public async Task<List<GetOutgoingFriendRequestsQueryResult>> GetOutgoingPendingRequestsAsync(Guid senderUserId, CancellationToken cancellationToken)
        {
            return await _context.Requests
                .AsNoTracking()
                .Where(r => r.SenderUserId == senderUserId           // gönderen benim
                         && r.Status == RequestStatus.Pending)       // ve henüz cevaplanmamış
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new GetOutgoingFriendRequestsQueryResult(
                    r.Id,
                    r.ReceiverUserId,
                    r.ReceiverUser.UserName!,                        // alıcının bilgileri
                    r.ReceiverUser.FullName,
                    r.ReceiverUser.ProfileUrl,
                    r.CreatedAt))
                .ToListAsync(cancellationToken);
        }

        // Geri çekme: isteği tamamen sil
        public async Task CancelRequestAsync(Request request, CancellationToken cancellationToken)
        {
            _context.Requests.Remove(request);
            await _context.SaveChangesAsync(cancellationToken);
        }



        // Benim bulunduğum arkadaşlık kayıtlarındaki "diğer kişi"leri getir
        public async Task<List<GetFriendsQueryResult>> GetFriendsAsync(Guid userId, CancellationToken cancellationToken)
        {
            return await _context.UserFriends
                .AsNoTracking()
                .Where(f => f.Users.Any(u => u.Id == userId))                 // içinde ben olan arkadaşlıklar
                .SelectMany(f => f.Users
                    .Where(u => u.Id != userId)                               // her kayıttan benim dışımdaki kişi
                    .Select(u => new { Friend = u, f.CreatedAt }))
                .OrderBy(x => x.Friend.UserName)                              // alfabetik
                .Select(x => new GetFriendsQueryResult(
                    x.Friend.Id,
                    x.Friend.UserName!,
                    x.Friend.FullName,
                    x.Friend.ProfileUrl,
                    x.CreatedAt))
                .ToListAsync(cancellationToken);
        }

        // İki kişi arasındaki arkadaşlık kaydını getir (AsNoTracking yok, çünkü silebiliriz)
        public Task<UserFriend?> GetFriendshipAsync(Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken)
        {
            return _context.UserFriends
                .FirstOrDefaultAsync(f => f.Users.Any(u => u.Id == firstUserId)
                                       && f.Users.Any(u => u.Id == secondUserId), cancellationToken);
        }

        // Arkadaşlık kaydını sil (AppUserUserFriend ara tablosundaki satırlar da otomatik silinir)
        public async Task RemoveFriendshipAsync(UserFriend friendship, CancellationToken cancellationToken)
        {
            _context.UserFriends.Remove(friendship);
            await _context.SaveChangesAsync(cancellationToken);
        }




        // Sadece arkadaşların Id'leri (isim, resim vb. gerekmiyor → hafif sorgu)
        public Task<List<Guid>> GetFriendIdsAsync(Guid userId, CancellationToken cancellationToken)
        {
            return _context.UserFriends
                .AsNoTracking()
                .Where(f => f.Users.Any(u => u.Id == userId))                       // içinde ben olan arkadaşlıklar
                .SelectMany(f => f.Users.Where(u => u.Id != userId).Select(u => u.Id))   // karşı taraf
                .ToListAsync(cancellationToken);
        }


    }
}