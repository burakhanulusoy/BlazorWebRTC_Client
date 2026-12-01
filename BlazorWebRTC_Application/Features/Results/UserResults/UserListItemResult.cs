using BlazorWebRTC_Application.Enums;

namespace BlazorWebRTC_Application.Features.Results.UserResults;

public record UserListItemResult(
    Guid Id,
    string UserName,
    string FullName,
    string? ProfileUrl,
    FriendshipStatus FriendshipStatus,   // yanýnda hangi buton gösterilecek
    Guid? PendingRequestId);             // bekleyen istek varsa Id'si (geri çek / kabul et butonlarý için)