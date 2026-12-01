namespace BlazorWebRTC_Application.Enums
{
    public enum FriendshipStatus
    {
        None,             // hiçbir iliþki yok ? "Arkadaþ Ekle"
        RequestSent,      // ben ona istek gönderdim ? "Ýstek Gönderildi / Geri Çek"
        RequestReceived,  // o bana istek gönderdi ? "Kabul Et / Reddet"
        Friends           // arkadaþýz ? "Arkadaþsýnýz"
    }
}