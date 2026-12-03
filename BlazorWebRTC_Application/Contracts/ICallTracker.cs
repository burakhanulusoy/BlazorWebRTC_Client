namespace BlazorWebRTC_Application.Contracts
{
    // Biten bir aramanın bilgisi: kim aradı, kim arandı, hiç açıldı mı?
    public record EndedCall(Guid CallerId, Guid CalleeId, bool WasAccepted);

    public interface ICallTracker
    {
        // Arama başlat. İki taraftan biri zaten görüşmedeyse false (meşgul).
        bool TryStartCall(Guid callerId, Guid calleeId);

        // Bu iki kişi arasında aktif (çalan ya da devam eden) görüşme var mı?
        bool AreInCall(Guid firstUserId, Guid secondUserId);

        // YENİ: Aranan kişi kabul etti
        void MarkAccepted(Guid userId);

        // DEĞİŞTİ: Görüşmeyi bitir, bitti bilgisini dön (görüşme yoksa null).
        // WasAccepted = false ise cevapsız arama demektir.
        EndedCall? EndCall(Guid userId);
    }
}