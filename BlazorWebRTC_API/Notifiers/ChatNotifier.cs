using BlazorWebRTC_API.Hubs;
using BlazorWebRTC_Application.Contracts;
using BlazorWebRTC_Application.Features.Results.MessageResults;
using Microsoft.AspNetCore.SignalR;

namespace BlazorWebRTC_API.Notifiers
{
    // IHubContext<UserHub>: UserHub'a bağlı client'lara hub'ın dışından ulaşmanın yolu
    public class ChatNotifier(IHubContext<UserHub> _hubContext) : IChatNotifier
    {
        public Task NotifyMessageAsync(Guid receiverUserId, MessageResult message)
        {
            // Alıcının bütün açık sekmelerine "MessageReceived" + mesajın kendisi
            return _hubContext.Clients
                .User(receiverUserId.ToString())
                .SendAsync(UserHub.MessageReceivedEvent, message);
        }

        public Task NotifyMessagesReadAsync(Guid senderUserId, Guid readerUserId, DateTime readAt)
        {
            // Mesajları GÖNDEREN kişiye: "readerUserId, mesajlarını readAt zamanında okudu"
            return _hubContext.Clients
                .User(senderUserId.ToString())
                .SendAsync(UserHub.MessagesReadEvent, readerUserId, readAt);
        }

    }
}