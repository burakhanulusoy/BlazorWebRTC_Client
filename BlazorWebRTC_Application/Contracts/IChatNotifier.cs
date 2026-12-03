using BlazorWebRTC_Application.Features.Results.MessageResults;

namespace BlazorWebRTC_Application.Contracts
{
    // GÖREVİ: "Bu kişiye yeni mesaj geldi" bilgisini anlık iletmek.
    // Application, SignalR'ı BİLMEZ. Sadece "haber ver" der.
    // Nasıl haber verildiği (SignalR) API katmanındaki implementasyonun işi.
    public interface IChatNotifier
    {
        Task NotifyMessageAsync(Guid receiverUserId, MessageResult message);

        // "Gönderdiğin mesajlar okundu" bilgisini mesajı gönderen kişiye ilet
        Task NotifyMessagesReadAsync(Guid senderUserId, Guid readerUserId, DateTime readAt);
    }
}