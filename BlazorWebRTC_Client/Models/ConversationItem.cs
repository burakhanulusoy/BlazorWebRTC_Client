namespace BlazorWebRTC_Client.Models;

// API'deki GetConversationsQueryResult'ın client karşılığı
public record ConversationItem(
    Guid FriendUserId,
    string UserName,
    string FullName,
    string? ProfileUrl,
    string LastMessage,
    DateTime LastMessageSentAt,
    bool IsLastMessageMine,
    int UnreadCount);