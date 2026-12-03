using BlazorWebRTC_Application.Contracts;

namespace BlazorWebRTC_Infrastructure.Services
{
    public class CallTracker : ICallTracker
    {
        // Bir görüşmenin bilgisi. İki kullanıcı da AYNI nesneyi gösterir.
        private sealed class ActiveCall
        {
            public Guid CallerId { get; init; }
            public Guid CalleeId { get; init; }
            public bool Accepted { get; set; }   // aranan kabul etti mi?
        }

        // KullanıcıId → içinde olduğu görüşme
        //   Ali  → {Ali arıyor, Ayşe aranıyor, kabul: hayır}
        //   Ayşe → (aynı nesne)
        private readonly Dictionary<Guid, ActiveCall> _calls = new();
        private readonly object _lock = new();

        public bool TryStartCall(Guid callerId, Guid calleeId)
        {
            lock (_lock)
            {
                if (_calls.ContainsKey(callerId) || _calls.ContainsKey(calleeId))
                    return false;

                var call = new ActiveCall { CallerId = callerId, CalleeId = calleeId };
                _calls[callerId] = call;
                _calls[calleeId] = call;
                return true;
            }
        }

        public bool AreInCall(Guid firstUserId, Guid secondUserId)
        {
            lock (_lock)
            {
                return firstUserId != secondUserId
                    && _calls.TryGetValue(firstUserId, out var call)
                    && (call.CallerId == secondUserId || call.CalleeId == secondUserId);
            }
        }

        public void MarkAccepted(Guid userId)
        {
            lock (_lock)
            {
                if (_calls.TryGetValue(userId, out var call))
                    call.Accepted = true;
            }
        }

        public EndedCall? EndCall(Guid userId)
        {
            lock (_lock)
            {
                if (!_calls.Remove(userId, out var call))
                    return null;

                // Karşı tarafın kaydını da sil
                var peerId = call.CallerId == userId ? call.CalleeId : call.CallerId;
                _calls.Remove(peerId);

                return new EndedCall(call.CallerId, call.CalleeId, call.Accepted);
            }
        }
    }
}