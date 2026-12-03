namespace BlazorWebRTC_Application.Contracts
{
    // GÖREVİ: Hangi kullanıcının şu an bağlı (çevrimiçi) olduğunu takip etmek.
    // Interface Application'da, implementasyonu Infrastructure'da (her zamanki kuralımız).
    public interface IPresenceTracker
    {
        // Bağlantı eklendi. Kullanıcının İLK bağlantısıysa true döner → "az önce çevrimiçi oldu"
        bool UserConnected(Guid userId, string connectionId);

        // Bağlantı koptu. Kullanıcının SON bağlantısıysa true döner → "az önce çevrimdışı oldu"
        bool UserDisconnected(Guid userId, string connectionId);

        // Verilen kullanıcılardan hangileri çevrimiçi? (ör. arkadaş listesinden çevrimiçi olanlar)
        List<Guid> GetOnlineUsers(IEnumerable<Guid> userIds);

        // Bu kullanıcı şu an çevrimiçi mi?
        bool IsOnline(Guid userId);
    }
}