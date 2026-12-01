namespace BlazorWebRTC_Application.Features.Results.FriendRequestResults;

// Bana gelen her istek için: isteðin kendisi + gönderen kiþinin bilgileri
public record GetIncomingFriendRequestsQueryResult(
    Guid RequestId,             // kabul/ret yaparken bu Id kullanýlacak
    Guid SenderUserId,
    string SenderUserName,
    string SenderFullName,
    string? SenderProfileUrl,
    DateTime SentAt);