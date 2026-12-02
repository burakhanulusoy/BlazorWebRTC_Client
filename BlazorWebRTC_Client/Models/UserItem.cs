namespace BlazorWebRTC_Client.Models;

public record UserItem(
    Guid Id,
    string UserName,
    string FullName,
    string? ProfileUrl,
    FriendshipStatus FriendshipStatus,   // string yerine enum
    Guid? PendingRequestId);             // bekleyen istek varsa Id'si (kabul/ret/geri çekme için)