namespace BlazorWebRTC_Client.Models;

// Bana gelen istek: gönderenin bilgileri
public record IncomingRequestItem(
    Guid RequestId,
    Guid SenderUserId,
    string SenderUserName,
    string SenderFullName,
    string? SenderProfileUrl,
    DateTime SentAt);

// Benim gönderdiğim istek: alıcının bilgileri
public record OutgoingRequestItem(
    Guid RequestId,
    Guid ReceiverUserId,
    string ReceiverUserName,
    string ReceiverFullName,
    string? ReceiverProfileUrl,
    DateTime SentAt);