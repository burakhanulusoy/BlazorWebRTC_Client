namespace BlazorWebRTC_Application.Features.Results.FriendRequestResults;

// Benim gönderdiðim her istek için: isteðin kendisi + alýcýnýn bilgileri
public record GetOutgoingFriendRequestsQueryResult(
    Guid RequestId,             // geri çekerken bu Id kullanýlacak
    Guid ReceiverUserId,
    string ReceiverUserName,
    string ReceiverFullName,
    string? ReceiverProfileUrl,
    DateTime SentAt);