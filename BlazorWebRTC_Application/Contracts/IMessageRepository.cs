using BlazorWebRTC_Application.Features.Results.MessageResults;

namespace BlazorWebRTC_Application.Contracts
{
    public interface IMessageRepository
    {
        // İki kişi arasındaki oda (yoksa null)
        Task<Guid?> GetRoomIdAsync(Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken);

        // Yeni oda oluştur, Id'sini dön
        Task<Guid> CreateRoomAsync(Guid senderUserId, Guid receiverUserId, CancellationToken cancellationToken);

        // Mesajı kaydet, kaydedilmiş halini dön (Id ve zaman veritabanında oluşuyor)
        Task<MessageResult> AddMessageAsync(Guid roomId, Guid senderUserId, string content, CancellationToken cancellationToken);

        // Odadaki mesajlar: "before" zamanından ÖNCEKİ en son "take" adet, eskiden yeniye sıralı
        Task<List<MessageResult>> GetMessagesAsync(Guid roomId, DateTime? beforeUtc, int take, CancellationToken cancellationToken);


        // Odadaki, KARŞI TARAFTAN gelen okunmamış mesajları "okundu" yap.
        // Gerçekten okunmamış mesaj varsa okunma zamanını, yoksa null döner.
        Task<DateTime?> MarkAsReadAsync(Guid roomId, Guid readerUserId, CancellationToken cancellationToken);

        // Kullanıcının bütün sohbetleri (son mesaj + okunmamış sayısı)
        Task<List<GetConversationsQueryResult>> GetConversationsAsync(Guid userId, CancellationToken cancellationToken);


    }
}