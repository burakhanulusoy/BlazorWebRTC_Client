using BlazorWebRTC_Application.Contracts;
using BlazorWebRTC_Application.Features.Commands.CallCommands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace BlazorWebRTC_API.Hubs
{
    [Authorize]
    public class UserHub(IPresenceTracker _presenceTracker,
                         IFriendshipRepository _friendshipRepository,
                         ICallTracker _callTracker,
                         ISender _sender) : Hub   // YENİ: ISender = MediatR'ın "command gönder" arayüzü
    {
        // ---------- Çevrimiçi durumu ----------
        public const string FriendOnlineEvent = "FriendOnline";
        public const string FriendOfflineEvent = "FriendOffline";
        public const string OnlineFriendsEvent = "OnlineFriends";

        // ---------- Mesajlaşma ----------
        public const string MessageReceivedEvent = "MessageReceived";
        public const string FriendTypingEvent = "FriendTyping";
        public const string MessagesReadEvent = "MessagesRead";

        // ---------- Görüntülü arama ----------
        public const string IncomingCallEvent = "IncomingCall";
        public const string CallAcceptedEvent = "CallAccepted";
        public const string CallRejectedEvent = "CallRejected";
        public const string CallEndedEvent = "CallEnded";
        public const string ReceiveOfferEvent = "ReceiveOffer";
        public const string ReceiveAnswerEvent = "ReceiveAnswer";
        public const string ReceiveIceCandidateEvent = "ReceiveIceCandidate";

        public const string CallRinging = "Ringing";
        public const string CallOffline = "Offline";
        public const string CallBusy = "Busy";
        public const string CallNotFriend = "NotFriend";

        // =====================================================================
        // BAĞLANTI
        // =====================================================================

        public override async Task OnConnectedAsync()
        {
            var userId = GetUserId();

            var becameOnline = _presenceTracker.UserConnected(userId, Context.ConnectionId);
            var friendIds = await _friendshipRepository.GetFriendIdsAsync(userId, Context.ConnectionAborted);

            if (becameOnline && friendIds.Count > 0)
                await Clients.Users(ToStrings(friendIds)).SendAsync(FriendOnlineEvent, userId);

            var onlineFriendIds = _presenceTracker.GetOnlineUsers(friendIds);
            await Clients.Caller.SendAsync(OnlineFriendsEvent, onlineFriendIds);

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = GetUserId();

            var becameOffline = _presenceTracker.UserDisconnected(userId, Context.ConnectionId);

            if (becameOffline)
            {
                // DEĞİŞTİ: Görüşmedeyken (ya da çalarken) düştüyse görüşmeyi bitir
                await FinishCallAsync(userId, CancellationToken.None);

                var friendIds = await _friendshipRepository.GetFriendIdsAsync(userId, CancellationToken.None);
                if (friendIds.Count > 0)
                    await Clients.Users(ToStrings(friendIds)).SendAsync(FriendOfflineEvent, userId);
            }

            await base.OnDisconnectedAsync(exception);
        }

        // =====================================================================
        // MESAJLAŞMA
        // =====================================================================

        public async Task Typing(Guid friendUserId)
        {
            var userId = GetUserId();

            if (!await _friendshipRepository.AreFriendsAsync(userId, friendUserId, Context.ConnectionAborted))
                return;

            await Clients.User(friendUserId.ToString()).SendAsync(FriendTypingEvent, userId);
        }

        // =====================================================================
        // GÖRÜNTÜLÜ ARAMA
        // =====================================================================

        public async Task<string> CallUser(Guid friendUserId)
        {
            var userId = GetUserId();

            if (!await _friendshipRepository.AreFriendsAsync(userId, friendUserId, Context.ConnectionAborted))
                return CallNotFriend;

            if (!_presenceTracker.IsOnline(friendUserId))
            {
                // YENİ: Çevrimdışı birini aradı → giriş yapınca görsün diye cevapsız arama olarak kaydet
                await _sender.Send(new RecordMissedCallCommand(userId, friendUserId), Context.ConnectionAborted);
                return CallOffline;
            }

            if (!_callTracker.TryStartCall(userId, friendUserId))
                return CallBusy;

            await Clients.User(friendUserId.ToString()).SendAsync(IncomingCallEvent, userId);
            return CallRinging;
        }

        public async Task AcceptCall(Guid callerId)
        {
            var userId = GetUserId();

            if (!_callTracker.AreInCall(userId, callerId))
                return;

            _callTracker.MarkAccepted(userId);   // YENİ: artık "cevapsız" sayılmaz
            await Clients.User(callerId.ToString()).SendAsync(CallAcceptedEvent, userId);
        }

        public async Task RejectCall(Guid callerId)
        {
            var userId = GetUserId();

            if (!_callTracker.AreInCall(userId, callerId))
                return;

            // Reddetme → cevapsız arama kaydı YOK (bilerek reddetti)
            _callTracker.EndCall(userId);
            await Clients.User(callerId.ToString()).SendAsync(CallRejectedEvent, userId);
        }

        // DEĞİŞTİ: Kapat / İptal / Cevap yok (arayanın 30 sn zamanlayıcısı)
        public Task EndCall() => FinishCallAsync(GetUserId(), Context.ConnectionAborted);

        public async Task SendOffer(Guid peerId, string sdp)
        {
            var userId = GetUserId();
            if (_callTracker.AreInCall(userId, peerId))
                await Clients.User(peerId.ToString()).SendAsync(ReceiveOfferEvent, userId, sdp);
        }

        public async Task SendAnswer(Guid peerId, string sdp)
        {
            var userId = GetUserId();
            if (_callTracker.AreInCall(userId, peerId))
                await Clients.User(peerId.ToString()).SendAsync(ReceiveAnswerEvent, userId, sdp);
        }

        public async Task SendIceCandidate(Guid peerId, string candidate)
        {
            var userId = GetUserId();
            if (_callTracker.AreInCall(userId, peerId))
                await Clients.User(peerId.ToString()).SendAsync(ReceiveIceCandidateEvent, userId, candidate);
        }

        // =====================================================================
        // YARDIMCILAR
        // =====================================================================

        // YENİ: Görüşmeyi bitirmenin ortak yolu (Kapat butonu ve bağlantı kopması aynı mantığı kullanıyor)
        private async Task FinishCallAsync(Guid userId, CancellationToken cancellationToken)
        {
            var ended = _callTracker.EndCall(userId);
            if (ended is null)
                return;

            // Karşı tarafa "görüşme bitti" de
            var peerId = ended.CallerId == userId ? ended.CalleeId : ended.CallerId;
            await Clients.User(peerId.ToString()).SendAsync(CallEndedEvent, userId);

            // Hiç açılmadan bittiyse → cevapsız arama
            if (!ended.WasAccepted)
                await _sender.Send(new RecordMissedCallCommand(ended.CallerId, ended.CalleeId), cancellationToken);
        }

        private Guid GetUserId() => Guid.Parse(Context.UserIdentifier!);

        private static List<string> ToStrings(IEnumerable<Guid> ids) => ids.Select(id => id.ToString()).ToList();
    }
}