using BlazorWebRTC_Application.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace BlazorWebRTC_API.Hubs
{
    // Hub nedir? Client'larla sürekli açık kalan (WebSocket) bir bağlantı.
    // REST'te client sorar, sunucu cevaplar. Hub'da ise sunucu da istediği an client'a mesaj gönderebilir.
    //
    // [Authorize]: Sadece geçerli token ile bağlanılabilir.
    // Böylece Context.UserIdentifier = token'daki kullanıcı Id'si olur.
    [Authorize]
    public class UserHub(IPresenceTracker _presenceTracker,
                         IFriendshipRepository _friendshipRepository) : Hub
    {
        // Client'a gönderdiğimiz olayların isimleri. Client da aynı isimleri dinleyecek.
        // Sabit olarak tutuyoruz ki iki tarafta yazım hatası olmasın.
        public const string FriendOnlineEvent = "FriendOnline";     // bir arkadaşın çevrimiçi oldu
        public const string FriendOfflineEvent = "FriendOffline";   // bir arkadaşın çevrimdışı oldu
        public const string OnlineFriendsEvent = "OnlineFriends";   // bağlandığın anda çevrimiçi arkadaşların
        public const string MessageReceivedEvent = "MessageReceived";   // yeni mesaj geldi
        public const string FriendTypingEvent = "FriendTyping";         // arkadaşın yazıyor
        public const string MessagesReadEvent = "MessagesRead";   // gönderdiğin mesajlar okundu
        // Client hub'a bağlandığında otomatik çalışır
        public override async Task OnConnectedAsync()
        {
            var userId = GetUserId();

            // 1) Bu bağlantıyı kaydet. İlk bağlantısıysa "yeni çevrimiçi oldu"
            var becameOnline = _presenceTracker.UserConnected(userId, Context.ConnectionId);

            // 2) Arkadaşlarının Id'leri
            var friendIds = await _friendshipRepository.GetFriendIdsAsync(userId, Context.ConnectionAborted);

            // 3) Yeni çevrimiçi olduysa SADECE ARKADAŞLARINA haber ver
            //    Clients.Users(...): token'daki Id'ye göre o kişilerin bütün açık bağlantılarına gönderir
            if (becameOnline && friendIds.Count > 0)
                await Clients.Users(ToStrings(friendIds)).SendAsync(FriendOnlineEvent, userId);

            // 4) Bağlanan kişiye: "şu an çevrimiçi olan arkadaşların bunlar"
            //    Clients.Caller: sadece bu bağlantıya gönderir
            var onlineFriendIds = _presenceTracker.GetOnlineUsers(friendIds);
            await Clients.Caller.SendAsync(OnlineFriendsEvent, onlineFriendIds);

            await base.OnConnectedAsync();
        }

        // Bağlantı koptuğunda (sekme kapandı, internet gitti, çıkış yapıldı) otomatik çalışır
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = GetUserId();

            // 1) Bağlantıyı sil. Son bağlantısıysa "çevrimdışı oldu"
            var becameOffline = _presenceTracker.UserDisconnected(userId, Context.ConnectionId);

            // 2) Gerçekten çevrimdışı olduysa arkadaşlarına haber ver
            //    (Bağlantı zaten koptuğu için Context.ConnectionAborted iptal edilmiş olur,
            //     bu yüzden burada CancellationToken.None kullanıyoruz.)
            if (becameOffline)
            {
                var friendIds = await _friendshipRepository.GetFriendIdsAsync(userId, CancellationToken.None);

                if (friendIds.Count > 0)
                    await Clients.Users(ToStrings(friendIds)).SendAsync(FriendOfflineEvent, userId);
            }

            await base.OnDisconnectedAsync(exception);
        }

        // CLIENT → HUB: "Şu arkadaşıma yazıyorum" sinyali.
        // Kaydedilmez, sadece karşı tarafa anlık iletilir.
        // Client bunu her tuşta değil, en fazla 2 saniyede bir çağıracak.
        public async Task Typing(Guid friendUserId)
        {
            var userId = GetUserId();

            // Sadece arkadaşlara gönderilsin (rastgele birine "yazıyor" spam'i olmasın)
            if (!await _friendshipRepository.AreFriendsAsync(userId, friendUserId, Context.ConnectionAborted))
                return;

            // Clients.User: o kişinin bütün açık sekmelerine
            await Clients.User(friendUserId.ToString()).SendAsync(FriendTypingEvent, userId);
        }

        // Token'daki kullanıcı Id'si (SignalR bunu NameIdentifier claim'inden, yani "sub"dan okuyor)
        private Guid GetUserId() => Guid.Parse(Context.UserIdentifier!);

        // Clients.Users string listesi istiyor
        private static List<string> ToStrings(IEnumerable<Guid> ids) => ids.Select(id => id.ToString()).ToList();
    }
}