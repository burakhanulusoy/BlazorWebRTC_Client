namespace BlazorWebRTC_Application.Features.Results.MessageResults;

// Sohbet listesindeki her satýr
public record GetConversationsQueryResult(
    Guid FriendUserId,
    string UserName,
    string FullName,
    string? ProfileUrl,
    string LastMessage,          // son mesajýn içeriði (önizleme)
    DateTime LastMessageSentAt,
    bool IsLastMessageMine,      // son mesajý ben mi yazdým? ("Sen: ..." diye göstermek için)
    int UnreadCount);            // bana gelen, okumadýðým mesaj sayýsý