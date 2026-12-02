namespace BlazorWebRTC_Client.Models;

public record FriendItem(
    Guid FriendUserId,
    string UserName,
    string FullName,
    string? ProfileUrl,
    DateTime FriendsSince);