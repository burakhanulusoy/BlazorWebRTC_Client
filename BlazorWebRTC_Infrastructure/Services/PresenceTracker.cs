using BlazorWebRTC_Application.Contracts;

namespace BlazorWebRTC_Infrastructure.Services
{
    // Çevrimiçi kullanıcıları BELLEKTE tutar.
    //
    // Yapı: KullanıcıId → o kullanıcının açık bağlantıları
    //   Ali  → { "conn-1", "conn-2" }   (iki sekme açık)
    //   Ayşe → { "conn-3" }
    //
    // Singleton olarak kaydedilecek: uygulama boyunca TEK bir örnek olur, herkes aynı listeyi görür.
    // Not: Bellekte tuttuğumuz için uygulama yeniden başlayınca liste sıfırlanır (sorun değil,
    // client'lar otomatik yeniden bağlanır). Birden fazla sunucu olsaydı Redis gerekirdi.
    public class PresenceTracker : IPresenceTracker
    {
        private readonly Dictionary<Guid, HashSet<string>> _onlineUsers = new();

        // Aynı anda birden fazla kişi bağlanıp kopabilir.
        // lock: Bir istek sözlüğü değiştirirken diğerinin araya girmesini engeller (veri bozulmasın).
        private readonly object _lock = new();

        public bool UserConnected(Guid userId, string connectionId)
        {
            lock (_lock)
            {
                // Kullanıcının zaten bağlantısı varsa: listeye ekle, "yeni çevrimiçi oldu" DEĞİL
                if (_onlineUsers.TryGetValue(userId, out var connections))
                {
                    connections.Add(connectionId);
                    return false;
                }

                // İlk bağlantısı: yeni kayıt aç → az önce çevrimiçi oldu
                _onlineUsers[userId] = new HashSet<string> { connectionId };
                return true;
            }
        }

        public bool UserDisconnected(Guid userId, string connectionId)
        {
            lock (_lock)
            {
                if (!_onlineUsers.TryGetValue(userId, out var connections))
                    return false;

                connections.Remove(connectionId);

                // Hâlâ başka açık sekmesi var → hâlâ çevrimiçi
                if (connections.Count > 0)
                    return false;

                // Son bağlantı da kapandı → listeden çıkar, az önce çevrimdışı oldu
                _onlineUsers.Remove(userId);
                return true;
            }
        }

        public List<Guid> GetOnlineUsers(IEnumerable<Guid> userIds)
        {
            lock (_lock)
            {
                return userIds.Where(_onlineUsers.ContainsKey).ToList();
            }
        }


        public bool IsOnline(Guid userId)
        {
            lock (_lock)
            {
                return _onlineUsers.ContainsKey(userId);
            }
        }

    }
}