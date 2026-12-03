using BlazorWebRTC_Application.Contracts;
using BlazorWebRTC_Application.Features.Results.MessageResults;
using BlazorWebRTC_Domain.Entities;
using BlazorWebRTC_Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace BlazorWebRTC_Persistence.Concrete
{
    public class MessageRepository(AppDbContext _context) : IMessageRepository
    {
        // Oda yönden bağımsız: Ali→Ayşe ile Ayşe→Ali aynı oda
        public Task<Guid?> GetRoomIdAsync(Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken)
        {
            return _context.MessageRooms
                .Where(r => (r.SenderUserId == firstUserId && r.ReceiverUserId == secondUserId) ||
                            (r.SenderUserId == secondUserId && r.ReceiverUserId == firstUserId))
                .Select(r => (Guid?)r.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Guid> CreateRoomAsync(Guid senderUserId, Guid receiverUserId, CancellationToken cancellationToken)
        {
            // Sender = odayı ilk açan (ilk mesajı gönderen), Receiver = karşı taraf
            var room = new MessageRoom
            {
                SenderUserId = senderUserId,
                ReceiverUserId = receiverUserId
            };

            await _context.MessageRooms.AddAsync(room, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return room.Id;
        }

        public async Task<MessageResult> AddMessageAsync(Guid roomId, Guid senderUserId, string content, CancellationToken cancellationToken)
        {
            var message = new Message
            {
                MessageRoomId = roomId,
                AppUserId = senderUserId,   // mesajı yazan
                MessageContent = content
            };

            await _context.Messages.AddAsync(message, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            // Id ve CreatedAt BaseEntity'de otomatik doldu
            return new MessageResult(message.Id, senderUserId, content, message.CreatedAt, null);
        }

        public async Task<List<MessageResult>> GetMessagesAsync(Guid roomId, DateTime? beforeUtc, int take, CancellationToken cancellationToken)
        {
            var query = _context.Messages
                .AsNoTracking()
                .Where(m => m.MessageRoomId == roomId);

            // Sayfalama: "şu zamandan daha eski" mesajlar (yukarı kaydırınca)
            if (beforeUtc is not null)
                query = query.Where(m => m.CreatedAt < beforeUtc);

            // En YENİ "take" adeti al (yeniden eskiye)...
            var messages = await query
                .OrderByDescending(m => m.CreatedAt)
                .Take(take)
                .Select(m => new MessageResult(m.Id, m.AppUserId, m.MessageContent, m.CreatedAt, m.ReadAt))
                .ToListAsync(cancellationToken);

            // ...sonra ekranda eskiden yeniye görünsün diye ters çevir
            messages.Reverse();
            return messages;
        }


        public async Task<DateTime?> MarkAsReadAsync(Guid roomId, Guid readerUserId, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;

            // ExecuteUpdateAsync: Kayıtları belleğe ÇEKMEDEN doğrudan veritabanında günceller.
            // Tek bir SQL'e dönüşür:  UPDATE "Messages" SET "ReadAt" = now WHERE ...
            // 100 okunmamış mesaj olsa bile tek sorgu (normal yöntemde 100 kayıt çekilip tek tek değiştirilirdi).
            var updatedCount = await _context.Messages
                .Where(m => m.MessageRoomId == roomId
                         && m.AppUserId != readerUserId      // sadece KARŞI TARAFIN mesajları (kendi mesajımı "okumam")
                         && m.ReadAt == null)                // henüz okunmamış olanlar
                .ExecuteUpdateAsync(setters => setters.SetProperty(m => m.ReadAt, now), cancellationToken);

            // Hiç güncellenen olmadıysa (zaten hepsi okunmuştu) null dön → karşı tarafa boşuna bildirim gitmesin
            return updatedCount > 0 ? now : null;
        }

        public async Task<List<GetConversationsQueryResult>> GetConversationsAsync(Guid userId, CancellationToken cancellationToken)
        {
            // 1) Veritabanından: içinde ben olan odalar + iki tarafın bilgisi + son mesaj + okunmamış sayısı
            //    (Hepsi TEK sorguda, alt sorgularla)
            var rooms = await _context.MessageRooms
                .AsNoTracking()
                .Where(r => r.SenderUserId == userId || r.ReceiverUserId == userId)
                .Select(r => new
                {
                    r.SenderUserId,
                    Sender = r.SenderUser == null ? null : new { r.SenderUser.Id, r.SenderUser.UserName, r.SenderUser.FullName, r.SenderUser.ProfileUrl },
                    Receiver = r.ReceiverUser == null ? null : new { r.ReceiverUser.Id, r.ReceiverUser.UserName, r.ReceiverUser.FullName, r.ReceiverUser.ProfileUrl },

                    // Odanın en son mesajı
                    LastMessage = r.Messages
                        .OrderByDescending(m => m.CreatedAt)
                        .Select(m => new { m.MessageContent, m.CreatedAt, m.AppUserId })
                        .FirstOrDefault(),

                    // Karşı taraftan gelen ve okunmamış mesaj sayısı
                    UnreadCount = r.Messages.Count(m => m.AppUserId != userId && m.ReadAt == null)
                })
                .ToListAsync(cancellationToken);

            // 2) Bellekte: "karşı taraf" kim, sonuç formatına çevir
            return rooms
                .Where(r => r.LastMessage is not null)    // hiç mesajı olmayan odayı listeleme
                .Select(r =>
                {
                    // Odayı ben açtıysam karşı taraf Receiver, o açtıysa Sender
                    var friend = r.SenderUserId == userId ? r.Receiver : r.Sender;
                    return new { friend, r.LastMessage, r.UnreadCount };
                })
                .Where(x => x.friend is not null)         // karşı taraf silinmişse (SetNull) listeleme
                .OrderByDescending(x => x.LastMessage!.CreatedAt)   // en son konuşulan en üstte
                .Select(x => new GetConversationsQueryResult(
                    x.friend!.Id,
                    x.friend.UserName!,
                    x.friend.FullName,
                    x.friend.ProfileUrl,
                    x.LastMessage!.MessageContent,
                    x.LastMessage.CreatedAt,
                    x.LastMessage.AppUserId == userId,
                    x.UnreadCount))
                .ToList();
        }

    }
}